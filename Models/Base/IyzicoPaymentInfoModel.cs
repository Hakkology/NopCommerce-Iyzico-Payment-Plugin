using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoPaymentInfoModel
{
    // ---- Kart alanları
    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.CardholderName")]
    public string CardholderName { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.CardNumber")]
    public string CardNumber { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.ExpireMonth")]
    public string ExpireMonth { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.ExpireYear")]
    public string ExpireYear { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.CardCode")]
    public string CardCode { get; set; } = string.Empty;

    // ---- Taksit seçimi (dropdown)
    [NopResourceDisplayName("Plugins.Payments.Paytr.Fields.Installment")]
    public string Installment { get; set; } = string.Empty;

    public bool InstallmentEnabled { get; set; } = true;
    public decimal ShoppingCartTotal { get; set; }
    public IList<SelectListItem> ExpireMonths { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> ExpireYears { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> InstallmentChoices { get; set; } = new List<SelectListItem>();
}
