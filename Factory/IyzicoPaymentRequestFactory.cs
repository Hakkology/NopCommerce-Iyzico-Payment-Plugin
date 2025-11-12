using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Models.Request;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;

namespace Nop.Plugin.Payments.Iyzico.Factory;

public class IyzicoPaymentRequestFactory : IIyzicoPaymentRequestFactory
{
    private readonly IWorkContext _workContext;
    private readonly IStoreContext _storeContext;
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService; 
    private readonly IShoppingCartService _shoppingCartService;
    private readonly ILocalizationService _localizationService;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IAddressService _addressService;
    private readonly ICountryService _countryService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ILogger _logger;
    private readonly IWebHelper _webHelper;

    public IyzicoPaymentRequestFactory(
        IWorkContext workContext,
        IStoreContext storeContext,
        IOrderService orderService,
        ICustomerService customerService,
        IShoppingCartService shoppingCartService,
        IAddressService addressService,
        ILocalizationService localizationService,
        IProductService productService,
        ILogger logger,
        ICategoryService categoryService,
        ICountryService countryService,
        IWebHelper webHelper)
    {
        _workContext = workContext;
        _storeContext = storeContext;
        _orderService = orderService;
        _customerService = customerService;
        _shoppingCartService = shoppingCartService;
        _addressService = addressService;
        _localizationService = localizationService;
        _productService = productService;
        _categoryService = categoryService;
        _countryService = countryService;
        _logger = logger;
        _webHelper = webHelper;
    }

    public async Task<IyzicoSecure3DPaymentRequest> PrepareSecure3DPaymentRequestAsync(
        ProcessPaymentRequest processPaymentRequest,
        IyzicoPaymentCardInfo paymentCard)
    {
        //await _logger.InformationAsync($"[Iyzico] 3DS hazırlığı başlıyor. paymentCard = {System.Text.Json.JsonSerializer.Serialize(paymentCard)}");
        //await _logger.InformationAsync($"[Iyzico] 3DS form verileri: OrderGuid={processPaymentRequest.OrderGuid}, CustomValues={string.Join(", ", processPaymentRequest.CustomValues.Select(kv => kv.Key + \":\" + kv.Value))}");

        var customer = await _workContext.GetCurrentCustomerAsync();
        var store = await _storeContext.GetCurrentStoreAsync();
        var language = await _workContext.GetWorkingLanguageAsync();
        var currency = await _workContext.GetWorkingCurrencyAsync();

        Address billingAddress = null;
        Address shippingAddress = null;


        billingAddress = customer.BillingAddressId.HasValue
            ? await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value)
            : null;

        shippingAddress = customer.ShippingAddressId.HasValue
            ? await _addressService.GetAddressByIdAsync(customer.ShippingAddressId.Value)
            : billingAddress;
        
        // ülke ve şehir fallback’leri
        var billingCountry = billingAddress?.CountryId > 0
            ? await _countryService.GetCountryByIdAsync(billingAddress.CountryId.Value)
            : null;

        var billingCity = !string.IsNullOrEmpty(billingAddress?.City)
            ? billingAddress.City
            : "Istanbul";

        var billingCountryName = !string.IsNullOrEmpty(billingCountry?.Name)
            ? billingCountry.Name
            : "Turkey";

        var shippingCountry = shippingAddress?.CountryId > 0
            ? await _countryService.GetCountryByIdAsync(shippingAddress.CountryId.Value)
            : null;

        var shippingCity = !string.IsNullOrEmpty(shippingAddress?.City)
            ? shippingAddress.City
            : "Istanbul";

        var shippingCountryName = !string.IsNullOrEmpty(shippingCountry?.Name)
            ? shippingCountry.Name
            : "Turkey";

        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
        //await _logger.InformationAsync($"[Iyzico] 3DS: Cart Count={cart?.Count}, OrderTotal={processPaymentRequest?.OrderTotal}");

        // taksit
        int installmentCount = 1;
        if (!string.IsNullOrEmpty(paymentCard.Installment) && paymentCard.Installment != "0")
        {
            if (int.TryParse(paymentCard.Installment, out var parsed) && parsed > 0)
                installmentCount = parsed;
        }

        // neytek api varsa identity number çekebilir, try da. Identity number nopta yok, denenecek.
        string identityNumber = "11111111111";

        try
        {
            if ((billingAddress?.Id ?? 0) > 0)
            {
                var attr = await _genericAttributeService
                    .GetAttributeAsync<Address, string>(billingAddress.Id, "TC/Vergi No", defaultValue: "11111111111");

                if (!string.IsNullOrEmpty(attr))
                    identityNumber = attr;
            }
        }
        catch (Exception ex)
        {
            await _logger.WarningAsync($"[Iyzico] 3DS: TC/Vergi No okunamadı, Neytek API yüklü mü ? BillingAddressId={billingAddress?.Id}. Hata={ex.Message}");
            identityNumber = "11111111111";
        }

        var paidPrice = processPaymentRequest.OrderTotal;
        List<IyzicoBasketItem> basketItems = new List<IyzicoBasketItem>();

        // kategoriler, önce listeyi al, sonra üst kategorileri al, yine de boş kalırsa undefined gönder, boş gitmemeli.
        foreach (var item in cart)
        {
            //await _logger.InformationAsync($"[Iyzico] 3DS: ProductId={item.ProductId}");
            var product = await _productService.GetProductByIdAsync(item.ProductId);
            var (unitPrice, _, _) = await _shoppingCartService.GetUnitPriceAsync(item, true);

            var productCategories = await _categoryService.GetProductCategoriesByProductIdAsync(item.ProductId);
            string category1 = "Undefined";
            string category2 = "Undefined";

            if (productCategories.Any())
            {
                var categoryNames = new List<string>();

                foreach (var pc in productCategories)
                {
                    var cat = await _categoryService.GetCategoryByIdAsync(pc.CategoryId);
                    if (cat == null)
                        continue;

                    categoryNames.Add(cat.Name);

                    if (cat.ParentCategoryId > 0)
                    {
                        var parent = await _categoryService.GetCategoryByIdAsync(cat.ParentCategoryId);
                        if (parent != null)
                            categoryNames.Add(parent.Name);
                    }
                }

                categoryNames = categoryNames.Distinct().ToList();

                category1 = !string.IsNullOrEmpty(categoryNames.ElementAtOrDefault(0))
                    ? categoryNames[0]
                    : "Undefined";

                category2 = !string.IsNullOrEmpty(categoryNames.ElementAtOrDefault(1))
                    ? categoryNames[1]
                    : "Undefined";
            }

            basketItems.Add(new IyzicoBasketItem
            {
                Id = item.Id.ToString(),
                Name = product.Name,
                Price = unitPrice * item.Quantity,
                Category1 = category1,
                Category2 = category2,
                ItemType = product.ProductType == ProductType.SimpleProduct ? "PHYSICAL" : "VIRTUAL"
            });
        }

        var request = new IyzicoSecure3DPaymentRequest
        {
            ConversationId = processPaymentRequest.OrderGuid.ToString("N"),
            Locale = language.UniqueSeoCode?.ToLower() == "en" ? "en" : "tr",
            Price = paidPrice,
            PaidPrice = paidPrice,
            Currency = currency?.CurrencyCode ?? "TRY",
            BasketId = processPaymentRequest.OrderGuid.ToString(),
            Installment = installmentCount,
            PaymentGroup = "PRODUCT",
            CallbackUrl = $"{_webHelper.GetStoreLocation()}PaymentIyzicoPublic/Callback",
            PaymentCard = new IyzicoPaymentCard
            {
                CardHolderName = paymentCard.CardholderName,
                CardNumber = paymentCard.CardNumber,
                ExpireMonth = paymentCard.ExpireMonth,
                ExpireYear = paymentCard.ExpireYear,
                Cvc = paymentCard.CardCode,
                RegisterCard = 0
            },
            Buyer = new IyzicoBuyer
            {
                Id = customer.Id.ToString(),
                Name = !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName : billingAddress?.FirstName ?? "Guest",
                Surname = !string.IsNullOrEmpty(customer.LastName) ? customer.LastName : billingAddress?.LastName ?? "User",
                Email = !string.IsNullOrEmpty(customer.Email) ? customer.Email : billingAddress?.Email ?? "guest@example.com",
                IdentityNumber = identityNumber,
                GsmNumber = !string.IsNullOrEmpty(customer.Phone) ? customer.Phone : billingAddress?.PhoneNumber,
                RegistrationDate = customer.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                LastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                RegistrationAddress = billingAddress?.Address1,
                City = billingCity,
                Country = billingCountryName,
                ZipCode = billingAddress?.ZipPostalCode,
                Ip = _webHelper.GetCurrentIpAddress(),
            },
            ShippingAddress = new IyzicoAddress
            {
                Address = shippingAddress?.Address1,
                City = shippingCity,
                Country = shippingCountryName,
                ZipCode = shippingAddress?.ZipPostalCode,
                ContactName = $"{shippingAddress?.FirstName} {shippingAddress?.LastName}"
            },
            BillingAddress = new IyzicoAddress
            {
                Address = billingAddress?.Address1,
                City = billingCity,
                Country = billingCountryName,
                ZipCode = billingAddress?.ZipPostalCode,
                ContactName = $"{billingAddress?.FirstName} {billingAddress?.LastName}"
            },
            BasketItems = basketItems
        };

        return request;
    }

    public async Task<IyzicoNon3DPaymentRequest> PrepareNon3DPaymentRequestAsync(
        ProcessPaymentRequest processPaymentRequest,
        IyzicoPaymentCardInfo paymentCard)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var store = await _storeContext.GetCurrentStoreAsync();
        var language = await _workContext.GetWorkingLanguageAsync();
        //var order = await _orderService.GetOrderByGuidAsync(processPaymentRequest.OrderGuid); // Burada daha sipariş yok, cart'tan oluşturulacak

        // Adresler, null ülke ve şehir boş gitmemeli
        var billingAddress = customer.BillingAddressId.HasValue
            ? await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value)
            : null;
        var billingCountry = billingAddress?.CountryId > 0
            ? await _countryService.GetCountryByIdAsync(billingAddress.CountryId.Value)
            : null;
        var billingCity = !string.IsNullOrEmpty(billingAddress?.City)
            ? billingAddress.City
            : "Istanbul";
        var billingCountryName = !string.IsNullOrEmpty(billingCountry?.Name)
            ? billingCountry.Name
            : "Turkey";

        var shippingAddress = customer.ShippingAddressId.HasValue
            ? await _addressService.GetAddressByIdAsync(customer.ShippingAddressId.Value)
            : null;
        var shippingCountry = shippingAddress?.CountryId > 0
            ? await _countryService.GetCountryByIdAsync(shippingAddress.CountryId.Value)
            : null;
        var shippingCity = !string.IsNullOrEmpty(shippingAddress?.City)
            ? shippingAddress.City
            : "Istanbul";
        var shippingCountryName = !string.IsNullOrEmpty(shippingCountry?.Name)
            ? shippingCountry.Name
            : "Turkey";

        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

        // Taksit
        int installmentCount = 1;
        if (!string.IsNullOrEmpty(paymentCard.Installment) && paymentCard.Installment != "0")
        {
            if (int.TryParse(paymentCard.Installment, out var parsed) && parsed > 0)
                installmentCount = parsed;
        }

        // neytek api varsa identity number çekebilir, try da. Identity number nopta yok, denenecek.
        string identityNumber = "11111111111";

        try
        {
            if ((billingAddress?.Id ?? 0) > 0)
            {
                var attr = await _genericAttributeService
                    .GetAttributeAsync<Address, string>(billingAddress.Id, "TC/Vergi No", defaultValue: "11111111111");

                if (!string.IsNullOrEmpty(attr))
                    identityNumber = attr;
            }
        }
        catch (Exception ex)
        {
            await _logger.WarningAsync($"[Iyzico] 3DS: TC/Vergi No okunamadı, Neytek API yüklü mü ? BillingAddressId={billingAddress?.Id}. Hata={ex.Message}");
            identityNumber = "11111111111";
        }

        var paidPrice = processPaymentRequest.OrderTotal;
        List<IyzicoBasketItem> basketItems = new List<IyzicoBasketItem>();

        foreach (var item in cart)
        {
            var product = await _productService.GetProductByIdAsync(item.ProductId);
            var (unitPrice, _, _) = await _shoppingCartService.GetUnitPriceAsync(item, true);

            var productCategories = await _categoryService.GetProductCategoriesByProductIdAsync(item.ProductId);
            string category1 = "Undefined";
            string category2 = "Undefined";

            if (productCategories.Any())
            {
                var categoryNames = new List<string>();

                foreach (var pc in productCategories)
                {
                    var cat = await _categoryService.GetCategoryByIdAsync(pc.CategoryId);
                    if (cat == null)
                        continue;

                    categoryNames.Add(cat.Name);

                    if (cat.ParentCategoryId > 0)
                    {
                        var parent = await _categoryService.GetCategoryByIdAsync(cat.ParentCategoryId);
                        if (parent != null)
                            categoryNames.Add(parent.Name);
                    }
                }

                categoryNames = categoryNames.Distinct().ToList();

                category1 = !string.IsNullOrEmpty(categoryNames.ElementAtOrDefault(0))
                    ? categoryNames[0]
                    : "Undefined";

                category2 = !string.IsNullOrEmpty(categoryNames.ElementAtOrDefault(1))
                    ? categoryNames[1]
                    : "Undefined";
            }

            basketItems.Add(new IyzicoBasketItem
            {
                Id = item.Id.ToString(),
                Name = product.Name,
                Price = unitPrice * item.Quantity,
                Category1 = category1,
                Category2 = category2,
                ItemType = product.ProductType == ProductType.SimpleProduct ? "PHYSICAL" : "VIRTUAL"
            });
        }

        var request = new IyzicoNon3DPaymentRequest
        {
            ConversationId = processPaymentRequest.OrderGuid.ToString("N"),
            Locale = language.UniqueSeoCode?.ToLower() == "en" ? "en" : "tr",
            Price = paidPrice,
            PaidPrice = paidPrice,
            BasketId = processPaymentRequest.OrderGuid.ToString(),
            Installment = installmentCount,
            PaymentCard = new IyzicoPaymentCard
            {
                CardHolderName = paymentCard.CardholderName,
                CardNumber = paymentCard.CardNumber,
                ExpireMonth = paymentCard.ExpireMonth,
                ExpireYear = paymentCard.ExpireYear,
                Cvc = paymentCard.CardCode,
                RegisterCard = 0
            },
            Buyer = new IyzicoBuyer
            {
                Id = customer.Id.ToString(),
                Name = customer.FirstName,
                Surname = customer.LastName,
                Email = customer.Email,
                IdentityNumber = identityNumber,
                GsmNumber = customer.Phone,
                RegistrationDate = customer.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                LastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                RegistrationAddress = billingAddress?.Address1,
                City = billingCity,
                Country = billingCountryName,
                ZipCode = billingAddress?.ZipPostalCode,
                Ip = _webHelper.GetCurrentIpAddress(),
            },
            ShippingAddress = new IyzicoAddress
            {
                Address = shippingAddress?.Address1,
                City = shippingCity,
                Country = shippingCountryName,
                ZipCode = shippingAddress?.ZipPostalCode,
                ContactName = shippingAddress?.FirstName + " " + shippingAddress?.LastName
            },
            BillingAddress = new IyzicoAddress
            {
                Address = billingAddress?.Address1,
                City = billingCity,
                Country = billingCountryName,
                ZipCode = billingAddress?.ZipPostalCode,
                ContactName = billingAddress?.FirstName + " " + billingAddress?.LastName
            },
            BasketItems = basketItems
        };

        return request;
    }
}
