using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Payments.Iyzico.Infrastructure;

/// <summary>
/// Represents the plugin route provider
/// </summary>
public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lang = GetLanguageRoutePattern();

        endpointRouteBuilder.MapControllerRoute(
            name: "Plugin.Payments.Iyzico.UpdateLocalization",
            pattern: "Admin/PaymentIyzicoPlugin/UpdateLocalization",
            defaults: new { controller = "PaymentIyzicoPlugin", action = "UpdateLocalization", area = AreaNames.ADMIN }
        );

        endpointRouteBuilder.MapControllerRoute(
            name: "Plugin.Payments.Iyzico.Callback",
            pattern: "Plugins/PaymentIyzico/Callback",
            defaults: new { controller = "PaymentIyzicoPublic", action = "Callback" }
        );

        endpointRouteBuilder.MapControllerRoute(
            name: "Plugin.Payments.Iyzico.GetInstallmentsByBin",
            pattern: "Plugins/PaymentIyzicoPublic/GetInstallmentsByBin",
            defaults: new { controller = "PaymentIyzicoPublic", action = "GetInstallmentsByBin" }
        );

        endpointRouteBuilder.MapControllerRoute(
            name: "Plugin.Payments.Iyzico.GetAllInstallments",
            pattern: "Plugins/PaymentIyzicoPublic/GetAllInstallments",
            defaults: new { controller = "PaymentIyzicoPublic", action = "GetAllInstallments" }
        );

        // Test controller routes (Admin)
        //endpointRouteBuilder.MapControllerRoute(
        //    name: "Plugin.Payments.IyzicoTest.GetBin",
        //    pattern: "Admin/PaymentIyzicoTest/GetBin",
        //    defaults: new { controller = "PaymentIyzicoTest", action = "GetBin", area = AreaNames.ADMIN }
        //);

        //endpointRouteBuilder.MapControllerRoute(
        //    name: "Plugin.Payments.IyzicoTest.GetInstallment",
        //    pattern: "Admin/PaymentIyzicoTest/GetInstallment",
        //    defaults: new { controller = "PaymentIyzicoTest", action = "GetInstallment", area = AreaNames.ADMIN }
        //);
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;
}