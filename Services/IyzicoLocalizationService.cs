using System.Globalization;
using Nop.Services.Localization;

namespace Nop.Plugin.Payments.Iyzico.Services;
public class IyzicoLocalizationService : IIyzicoLocalizationService
{
    private readonly ILocalizationService _localizationService;
    private readonly ILanguageService _languageService;

    public IyzicoLocalizationService(ILocalizationService localizationService, ILanguageService languageService)
    {
        _localizationService = localizationService;
        _languageService = languageService;
    }
    public async Task IyzicoDeleteLocalizationAsync()
    {
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Payments.Iyzico");
    }

    public async Task IyzicoInsertLocalizationAsync()
    {
        var languages = await _languageService.GetAllLanguagesAsync(showHidden: true);
        var tr = languages.FirstOrDefault(l =>
            (l.UniqueSeoCode?.Equals("tr", StringComparison.OrdinalIgnoreCase) ?? false) ||
            (l.LanguageCulture?.StartsWith("tr", true, CultureInfo.InvariantCulture) ?? false));

        var en = languages.FirstOrDefault(l =>
            (l.UniqueSeoCode?.Equals("en", StringComparison.OrdinalIgnoreCase) ?? false) ||
            (l.LanguageCulture?.StartsWith("en", true, CultureInfo.InvariantCulture) ?? false));

        var trResources = new Dictionary<string, string>
        {
            ["Plugins.Payments.Iyzico.Data"] = "Iyzico Verileri",
            ["Plugins.Payments.Iyzico.Settings"] = "Iyzico Ayarları",
            ["Plugins.Payments.Iyzico.ApiKey"] = "Api Anahtarı (Api Key)",
            ["Plugins.Payments.Iyzico.SecurityKey"] = "Güvenlik Anahtarı (Security Key)",
            ["Plugins.Payments.Iyzico.TestMode"] = "Test Modu",
            ["Plugins.Payments.Iyzico.Non3D"] = "3D Secure Olmadan (Non3D)",
            ["Plugins.Payments.Iyzico.NoInstallment"] = "Taksit İptali",
            ["Plugins.Payments.Iyzico.ShowHomepageBanner"] = "Anasayfa Banner'ı Göster",
            ["Plugins.Payments.Iyzico.Localization"] = "Lokalizasyon",
            ["Plugins.Payments.Iyzico.Localization.Update"] = "Lokalizasyonu Güncelle",

            ["Plugins.Payments.Iyzico.PaymentHeader"] = "Iyzico Ödeme Modülü",
            ["Plugins.Payments.Iyzico.PaymentCard"] = "Kart Bilgileri",
            ["Plugins.Payments.Iyzico.Fields.CardholderName"] = "Kart Sahibi",
            ["Plugins.Payments.Iyzico.Fields.CardNumber"] = "Kart Numarası",
            ["Plugins.Payments.Iyzico.Fields.ExpireDate"] = "Son Kullanma Tarihi",
            ["Plugins.Payments.Iyzico.Fields.ExpireMonth"] = "Son Kullanma Ayı",
            ["Plugins.Payments.Iyzico.Fields.ExpireYear"] = "Son Kullanma Yılı",
            ["Plugins.Payments.Iyzico.Fields.CardCode"] = "Güvenlik Kodu (CVV)",
            ["Plugins.Payments.Iyzico.Fields.Installment"] = "Taksit Seçimi",
            ["Plugins.Payments.Iyzico.Fields.BankName"] = "Banka",

            ["Payment.CardholderName.Required"] = "Kart sahibi adı zorunludur.",
            ["Payment.CardNumber.Wrong"] = "Geçerli bir kart numarası giriniz.",
            ["Payment.CardCode.Wrong"] = "Geçerli bir güvenlik kodu (CVV) giriniz.",
            ["Payment.ExpireMonth.Required"] = "Son kullanma ayı zorunludur.",
            ["Payment.ExpireYear.Required"] = "Son kullanma yılı zorunludur.",

            ["Plugins.Payments.Iyzico.Installments.EnterCard"] = "Taksit seçeneklerini görmek için kart numarasını girip butona basınız.",
            ["Plugins.Payments.Iyzico.Installments.Loading"] = "Yükleniyor...",
            ["Plugins.Payments.Iyzico.Installments.InvalidCard"] = "Geçerli bir kart numarası giriniz (en az 6 hane).",
            ["Plugins.Payments.Iyzico.Installments.NotFound"] = "Taksit bulunamadı",
            ["Plugins.Payments.Iyzico.Installments.Error"] = "Taksitler alınırken hata oluştu",
            ["Plugins.Payments.Iyzico.Installments"] = "Taksit Seçenekleri",
            ["Plugins.Payments.Iyzico.GetInstallments"] = "Taksitleri Getir",
            ["Plugins.Payments.Iyzico.Fields.Rate"] = "Oran",
            ["Plugins.Payments.Iyzico.Fields.Monthly"] = "Aylık",
            ["Plugins.Payments.Iyzico.Fields.Total"] = "Tutar",

            ["Plugins.Payments.Iyzico.TestAPI"] = "Test API",
            ["Plugins.Payments.Iyzico.BinCheck"] = "Bin Sorgula",
            ["Plugins.Payments.Iyzico.Installment"] = "Taksit Getir",
            ["Plugins.Payments.Iyzico.BinNumber"] = "Kart Bin Numarası",
            ["Plugins.Payments.Iyzico.Price"] = "Tutar (TL)",
            ["Plugins.Payments.Iyzico.GetInstallment"] = "Taksitleri Getir",
            ["Plugins.Payments.Iyzico.BinQuery"] = "Bin Sorgula",
            ["Plugins.Payments.Iyzico.Result"] = "Sonuç",

            ["Plugins.Payments.Iyzico.Error"] = "Hata oluştu",
            ["Plugins.Payments.Iyzico.Loading"] = "Yükleniyor...",
            ["Plugins.Payments.Iyzico.InvalidBin"] = "Geçerli bir bin numarası giriniz",
            ["Plugins.Payments.Iyzico.InvalidPrice"] = "Geçerli bir tutar giriniz"
        };

        var enResources = new Dictionary<string, string>
        {
            ["Plugins.Payments.Iyzico.Data"] = "Iyzico Data",
            ["Plugins.Payments.Iyzico.Settings"] = "Iyzico Settings",
            ["Plugins.Payments.Iyzico.ApiKey"] = "API Key",
            ["Plugins.Payments.Iyzico.SecurityKey"] = "Security Key",
            ["Plugins.Payments.Iyzico.TestMode"] = "Test Mode",
            ["Plugins.Payments.Iyzico.Non3D"] = "Non 3D Secure",
            ["Plugins.Payments.Iyzico.NoInstallment"] = "Installment Availability",
            ["Plugins.Payments.Iyzico.ShowHomepageBanner"] = "Show Homepage Banner",
            ["Plugins.Payments.Iyzico.Localization"] = "Localization",
            ["Plugins.Payments.Iyzico.Localization.Update"] = "Update Localization",

            ["Plugins.Payments.Iyzico.PaymentHeader"] = "Iyzico Payment Module",
            ["Plugins.Payments.Iyzico.PaymentCard"] = "Card Information",
            ["Plugins.Payments.Iyzico.Fields.CardholderName"] = "Cardholder Name",
            ["Plugins.Payments.Iyzico.Fields.CardNumber"] = "Card Number",
            ["Plugins.Payments.Iyzico.Fields.ExpireDate"] = "Expiration Date",
            ["Plugins.Payments.Iyzico.Fields.ExpireMonth"] = "Expire Month",
            ["Plugins.Payments.Iyzico.Fields.ExpireYear"] = "Expire Year",
            ["Plugins.Payments.Iyzico.Fields.CardCode"] = "Security Code (CVV)",
            ["Plugins.Payments.Iyzico.Fields.Installment"] = "Installment",
            ["Plugins.Payments.Iyzico.Fields.BankName"] = "Bank",

            ["Payment.CardholderName.Required"] = "Cardholder name is required.",
            ["Payment.CardNumber.Wrong"] = "Please enter a valid card number.",
            ["Payment.CardCode.Wrong"] = "Please enter a valid security code (CVV).",
            ["Payment.ExpireMonth.Required"] = "Expire month is required.",
            ["Payment.ExpireYear.Required"] = "Expire year is required.",

            ["Plugins.Payments.Iyzico.Installments.EnterCard"] = "Enter the card number and click the button to see installment options.",
            ["Plugins.Payments.Iyzico.Installments.Loading"] = "Loading...",
            ["Plugins.Payments.Iyzico.Installments.InvalidCard"] = "Enter a valid card number (at least 6 digits).",
            ["Plugins.Payments.Iyzico.Installments.NotFound"] = "No installments found",
            ["Plugins.Payments.Iyzico.Installments.Error"] = "An error occurred while fetching installments",
            ["Plugins.Payments.Iyzico.Installments"] = "Installment Options",
            ["Plugins.Payments.Iyzico.GetInstallments"] = "Get Installments",
            ["Plugins.Payments.Iyzico.Fields.Rate"] = "Rate",
            ["Plugins.Payments.Iyzico.Fields.Monthly"] = "Monthly",
            ["Plugins.Payments.Iyzico.Fields.Total"] = "Total",

            ["Plugins.Payments.Iyzico.TestAPI"] = "Test API",
            ["Plugins.Payments.Iyzico.BinCheck"] = "BIN Check",
            ["Plugins.Payments.Iyzico.Installment"] = "Get Installments",
            ["Plugins.Payments.Iyzico.BinNumber"] = "Card BIN Number",
            ["Plugins.Payments.Iyzico.Price"] = "Amount (TRY)",
            ["Plugins.Payments.Iyzico.GetInstallment"] = "Fetch Installments",
            ["Plugins.Payments.Iyzico.BinQuery"] = "Query BIN",
            ["Plugins.Payments.Iyzico.Result"] = "Result",

            ["Plugins.Payments.Iyzico.Error"] = "An error occurred",
            ["Plugins.Payments.Iyzico.Loading"] = "Loading...",
            ["Plugins.Payments.Iyzico.InvalidBin"] = "Please enter a valid BIN",
            ["Plugins.Payments.Iyzico.InvalidPrice"] = "Please enter a valid amount"
        };

        await _localizationService.AddOrUpdateLocaleResourceAsync(trResources, tr?.Id ?? 0);
        await _localizationService.AddOrUpdateLocaleResourceAsync(enResources, en?.Id ?? 0);
    }

    public async Task IyzicoUpdateLocalizationAsync()
    {
        await IyzicoDeleteLocalizationAsync();
        await IyzicoInsertLocalizationAsync();
    }
}
