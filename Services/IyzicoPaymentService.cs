using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Iyzico.Factory;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Models.Plugin;
using Nop.Plugin.Payments.Iyzico.Models.Response;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;

namespace Nop.Plugin.Payments.Iyzico.Services;
public class IyzicoPaymentService : IIyzicoPaymentService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IIyzicoSettingsService _iyzicoSettingsService;
    private readonly IIyzicoPaymentRequestFactory _iyzicoPaymentRequestFactory;
    private readonly IWorkContext _workContext;
    private readonly IStoreContext _storeContext;
    private readonly IWebHelper _webHelper;
    private readonly IOrderService _orderService;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IOrderProcessingService _orderProcessingService;
    private readonly IOrderTotalCalculationService _orderTotalCalculationService;
    private readonly ILogger _logger;

    public IyzicoPaymentService(
        IHttpClientFactory httpClientFactory, 
        IIyzicoSettingsService iyzicoSettingsService,
        IIyzicoPaymentRequestFactory iyzicoPaymentRequestFactory,
        IOrderService orderService,
        IOrderProcessingService orderProcessingService,
        IWorkContext workContext,
        ILogger logger,
        IWebHelper webHelper,
        IStoreContext storeContext,
        IShoppingCartService shoppingCartService,
        IOrderTotalCalculationService orderTotalCalculationService)
    {
        _httpClientFactory = httpClientFactory;
        _iyzicoSettingsService = iyzicoSettingsService;
        _iyzicoPaymentRequestFactory = iyzicoPaymentRequestFactory;
        _orderService = orderService;
        _orderProcessingService = orderProcessingService;
        _workContext = workContext;
        _webHelper = webHelper;
        _logger = logger;
        _storeContext = storeContext;
        _shoppingCartService = shoppingCartService;
        _orderTotalCalculationService = orderTotalCalculationService;
    }

    /// <summary>
    /// Iyzico API auth için gerekli header'ı oluşturur
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    private string GenerateAuthorization(IyzicoPluginSettings settings, string uriPath, string requestBody)
    {
        var apiKey = settings.ApiKey;
        var secretKey = settings.SecurityKey;

        //Random key (timestamp + sabit suffix)
        var randomKey = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + "NOPIyzico";

        // Payload (randomKey + uriPath + requestBody)
        var payload = string.IsNullOrEmpty(requestBody)
            ? randomKey + uriPath
            : randomKey + uriPath + requestBody;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var signatureHex = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

        var authorizationString =
            $"apiKey:{apiKey}&randomKey:{randomKey}&signature:{signatureHex}";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(authorizationString));

        return $"IYZWSv2 {base64}";
    }

    public async Task<IyzicoBasePaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest, IyzicoPaymentCardInfo paymentCard)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        IyzicoBasePaymentResponse result = new();
        if (settings.Non3D)
            result = await ProcessPaymentNon3DAsync(settings, processPaymentRequest, paymentCard);
        else
            result = await ProcessPaymentSecure3DAsync(settings, processPaymentRequest, paymentCard);

        return result;
    }

    public async Task<IyzicoPaymentDetailResponse?> ConfirmPaymentSecure3DAsync(
        string paymentId, string conversationId, string conversationData)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var lang = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();

        var url = IyzicoDefaults.GetPayment3DEndpoint(settings.TestMode);

        var body = new
        {
            locale = lang.UniqueSeoCode ?? "tr",
            paymentId,
            conversationId,
            conversationData
        };

        var json = JsonSerializer.Serialize(body);
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.Payment3DPath, json));

        var response = await httpClient.SendAsync(request);
        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Iyzico API error: {response.StatusCode} - {responseJson}");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        return JsonSerializer.Deserialize<IyzicoPaymentDetailResponse>(responseJson, options);
    }

    private async Task<IyzicoSecure3DPaymentInitResponse?> ProcessPaymentSecure3DAsync(
        IyzicoPluginSettings iyzicoPluginSettings,
        ProcessPaymentRequest processPaymentRequest,
        IyzicoPaymentCardInfo paymentCard)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var url = IyzicoDefaults.GetPayment3DInitEndpoint(iyzicoPluginSettings.TestMode);

        await _logger.InformationAsync($"Iyzico 3DS çağrısı başlatılıyor. OrderGuid={processPaymentRequest.OrderGuid}, Url={url}");

        var paymentRequest = await _iyzicoPaymentRequestFactory
            .PrepareSecure3DPaymentRequestAsync(processPaymentRequest, paymentCard);

        var json = JsonSerializer.Serialize(paymentRequest, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        httpRequest.Headers.Add("Authorization",
            GenerateAuthorization(iyzicoPluginSettings, IyzicoDefaults.Payment3DInitPath, json));

        var response = await httpClient.SendAsync(httpRequest);
        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            await _logger.ErrorAsync($"Iyzico 3DS hata. StatusCode={(int)response.StatusCode}, Body={responseJson}");
            throw new Exception($"Iyzico API error: {response.StatusCode} - {responseJson}");
        }

        await _logger.InformationAsync($"Iyzico 3DS Init başarılı. Response={responseJson}");

        return JsonSerializer.Deserialize<IyzicoSecure3DPaymentInitResponse>(responseJson);
    }

    private async Task<IyzicoNon3DPaymentResponse?> ProcessPaymentNon3DAsync(
        IyzicoPluginSettings iyzicoPluginSettings,
        ProcessPaymentRequest processPaymentRequest,
        IyzicoPaymentCardInfo paymentCard)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var url = IyzicoDefaults.GetPaymentNon3DEndpoint(iyzicoPluginSettings.TestMode);

        await _logger.InformationAsync($"Iyzico Non3D Payment başlatılıyor. OrderGuid={processPaymentRequest.OrderGuid}, Url={url}");

        var paymentRequest = await _iyzicoPaymentRequestFactory
            .PrepareNon3DPaymentRequestAsync(processPaymentRequest, paymentCard);

        var json = JsonSerializer.Serialize(paymentRequest, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        httpRequest.Headers.Add("Authorization",
            GenerateAuthorization(iyzicoPluginSettings, IyzicoDefaults.PaymentNon3DPath, json));

        var response = await httpClient.SendAsync(httpRequest);
        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            await _logger.ErrorAsync($"Iyzico Non3D Payment hata. StatusCode={(int)response.StatusCode}, Body={responseJson}");
            throw new Exception($"Iyzico API error: {response.StatusCode} - {responseJson}");
        }

        await _logger.InformationAsync($"Iyzico Non3D Payment başarılı. Response={responseJson}");

        return JsonSerializer.Deserialize<IyzicoNon3DPaymentResponse>(responseJson);
    }

    public async Task<IyzicoPaymentRefundResponse> ProcessPaymentRefundAsync(string paymentId, decimal amount)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var lang = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();
        var workingCurrency = await _workContext.GetWorkingCurrencyAsync();
        var ip = _webHelper.GetCurrentIpAddress();

        var url = IyzicoDefaults.GetPaymentRefundEndpoint(settings.TestMode);

        // Sandbox ortamı için mock id kullan
        if (settings.TestMode && string.IsNullOrEmpty(paymentId))
            paymentId = "mock00007iyzihostrfn";

        var body = new
        {
            locale = lang.UniqueSeoCode ?? "tr",
            conversationId = Guid.NewGuid().ToString("N"),
            price = amount,
            paymentId,
            currency = workingCurrency.CurrencyCode,
            ip
        };

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.PaymentRefundPath, json));

        var response = await httpClient.SendAsync(request);
        var responseJson = await response.Content.ReadAsStringAsync();

        await _logger.InformationAsync($"[Iyzico] Refund çağrısı. PaymentId={paymentId}, Mode={(settings.TestMode ? "Sandbox" : "Live")}, Response={responseJson}");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        return JsonSerializer.Deserialize<IyzicoPaymentRefundResponse>(responseJson, options);
    }

    public async Task<IyzicoPaymentCancelResponse> ProcessPaymentCancelAsync(string paymentId)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var lang = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();
        var ip = _webHelper.GetCurrentIpAddress();

        var url = IyzicoDefaults.GetPaymentCancelEndpoint(settings.TestMode);

        var body = new
        {
            locale = lang.UniqueSeoCode ?? "tr",
            conversationId = Guid.NewGuid().ToString("N"),
            paymentId,
            ip
        };

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.PaymentCancelPath, json));

            var response = await httpClient.SendAsync(request);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                await _logger.ErrorAsync($"[Iyzico] Cancel hata. PaymentId={paymentId}, StatusCode={(int)response.StatusCode}, Body={responseJson}");
                return new IyzicoPaymentCancelResponse
                {
                    Status = "failure",
                    PaymentId = paymentId
                };
            }

            await _logger.InformationAsync($"[Iyzico] Cancel başarılı. PaymentId={paymentId}, Response={responseJson}");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            return JsonSerializer.Deserialize<IyzicoPaymentCancelResponse>(responseJson, options)
                   ?? new IyzicoPaymentCancelResponse { Status = "failure", PaymentId = paymentId };
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"[Iyzico] Cancel işleminde hata: {ex.Message}", ex);
            return new IyzicoPaymentCancelResponse
            {
                Status = "failure",
                PaymentId = paymentId,
                ErrorMessage = ex.Message
            };
        }
    }


    public async Task<IyzicoPaymentDetailResponse> GetPaymentDetailsAsync(string paymentId)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var currentLanguage = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();

        var locale = currentLanguage.UniqueSeoCode;
        var conversationId = Guid.NewGuid().ToString();
        var url = IyzicoDefaults.GetPaymentDetailsEndpoint(settings.TestMode);

        var postData = new
        {
            locale,
            conversationId,
            paymentId
        };

        var json = JsonSerializer.Serialize(postData);
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.PaymentDetailsPath, json));
        var response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Iyzico API error: {response.StatusCode} - {error}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        return JsonSerializer.Deserialize<IyzicoPaymentDetailResponse>(responseJson, options);
    }

    public async Task CompletePaymentProcessAsync(
    Order order,
    string merchantOid,
    string status,
    string? failReason = null,
    string? totalAmount = null,
    string? refundAmount = null,
    bool? isPartialRefund = null)
    {
        // map Iyzico status => Nop PaymentStatus
        var newPaymentStatus = status?.ToLowerInvariant() switch
        {
            "success" => PaymentStatus.Paid,
            "failed" => PaymentStatus.Voided,
            "refunded" => PaymentStatus.Refunded,
            _ => PaymentStatus.Pending
        };

        var noteText = $"Iyzico callback received. " +
                       $"Status={status}, MerchantOid={merchantOid}, " +
                       $"Amount={totalAmount}";

        if (!string.IsNullOrEmpty(refundAmount) && refundAmount != "0")
            noteText += $", RefundAmount={refundAmount}";

        if (!string.IsNullOrEmpty(failReason))
            noteText += $", Reason={failReason}";

        await _orderService.InsertOrderNoteAsync(new OrderNote
        {
            OrderId = order.Id,
            Note = noteText,
            DisplayToCustomer = false,
            CreatedOnUtc = DateTime.UtcNow
        });

        switch (newPaymentStatus)
        {
            case PaymentStatus.Authorized:
                if (_orderProcessingService.CanMarkOrderAsAuthorized(order))
                {
                    await _orderProcessingService.MarkAsAuthorizedAsync(order);
                    await _logger.InformationAsync($"Iyzico - Sipariş {order.Id} authorized olarak işaretlendi.");
                }
                break;

            case PaymentStatus.Paid:
                if (order.PaymentStatus != PaymentStatus.Paid && _orderProcessingService.CanMarkOrderAsPaid(order))
                {
                    order.AuthorizationTransactionId = merchantOid;
                    await _orderService.UpdateOrderAsync(order);

                    await _orderProcessingService.MarkOrderAsPaidAsync(order);
                    await _logger.InformationAsync($"Iyzico - Sipariş {order.Id} ödendi olarak işaretlendi.");
                }
                else
                {
                    await _logger.InformationAsync($"Iyzico - Sipariş {order.Id} zaten ödenmişti, tekrar işlem yapılmadı.");
                }
                break;

            case PaymentStatus.Refunded:
                if (await _orderProcessingService.CanRefundAsync(order))
                {
                    if (isPartialRefund.Value)
                    {
                        var refundValue = 0m;
                        decimal.TryParse(refundAmount, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out refundValue);

                        await _orderProcessingService.PartiallyRefundAsync(order, refundValue);
                        await _logger.InformationAsync(
    $"Iyzico - Sipariş {order.Id} kısmi iade edildi. RefundAmount={refundAmount}, RefundedAmount={order.RefundedAmount}, OrderTotal={order.OrderTotal}");
                    }
                    else
                    {
                        await _orderProcessingService.RefundAsync(order);
                        await _logger.InformationAsync(
    $"Iyzico - Sipariş {order.Id} tamamen iade edildi. RefundAmount={refundAmount}, RefundedAmount={order.RefundedAmount}");
                    }
                }
                break;

            case PaymentStatus.Voided:
                if (_orderProcessingService.CanCancelOrder(order))
                {
                    await _orderProcessingService.CancelOrderAsync(order, notifyCustomer: true);
                    await _logger.WarningAsync($"Iyzico - Sipariş {order.Id} iptal edildi. Sebep: {failReason}");
                }
                break;

            default:
                await _logger.WarningAsync($"Iyzico - Sipariş {order.Id} için bilinmeyen durum: {status}");
                break;
        }
    }

    public async Task<IyzicoPaymentBinResponse?> GetBinDetailAsync(string binNumber)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var currentLanguage = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();

        var locale = currentLanguage.UniqueSeoCode;
        var conversationId = Guid.NewGuid().ToString();
        var url = IyzicoDefaults.GetBinCheckEndpoint(settings.TestMode); 

        var postData = new
        {
            locale,
            conversationId,
            binNumber
        };

        var json = JsonSerializer.Serialize(postData);
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.BinCheckPath, json));
        var response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Iyzico API error: {response.StatusCode} - {error}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IyzicoPaymentBinResponse>(responseJson);
    }

    public async Task<IyzicoPaymentInstallmentResponse?> GetInstallmentRatesAsync(string? binNumber = null)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var currentLanguage = await _workContext.GetWorkingLanguageAsync();
        var httpClient = _httpClientFactory.CreateClient();

        var locale = currentLanguage.UniqueSeoCode;
        var conversationId = Guid.NewGuid().ToString();
        var url = IyzicoDefaults.GetInstallmentRatesEndpoint(settings.TestMode);

        var customer = await _workContext.GetCurrentCustomerAsync();
        var store = await _storeContext.GetCurrentStoreAsync();

        decimal price = 1M;
        try
        {
            // http context istiyor bunlar ve install da problem yaratıyor.
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
            var (shoppingCartTotal, _, _, _, _, _) =
                await _orderTotalCalculationService.GetShoppingCartTotalAsync(cart, useRewardPoints: null, usePaymentMethodAdditionalFee: true);

            price = shoppingCartTotal ?? 0M;
        }
        catch
        {
            price = 1M;
        }

        var postData = new
        {
            locale,
            conversationId,
            binNumber, 
            price = price.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)
        };

        var json = JsonSerializer.Serialize(postData);
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Authorization", GenerateAuthorization(settings, IyzicoDefaults.InstallmentRatesPath, json));
        var response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Iyzico API error: {response.StatusCode} - {error}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IyzicoPaymentInstallmentResponse>(responseJson);
    }
}
