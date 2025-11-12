using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico;
public static class IyzicoDefaults
{
    public static string SystemName => "Payments.Iyzico";
    public static string PluginVersion => "1.00";
    public static string ViewPath => "~/Plugins/Payments.Iyzico/Views/";
    public static string ConfigureViewPath => "~/Plugins/Payments.Iyzico/Views/Configure.cshtml";
    public static string ControllerName => "PaymentIyzicoPlugin";

    // Base URLs
    public static string SandboxBaseUrl => "https://sandbox-api.iyzipay.com";
    public static string ProductionBaseUrl => "https://api.iyzipay.com";
    public static string GetBaseUrl(bool testMode) => testMode ? SandboxBaseUrl : ProductionBaseUrl;

    // BIN Check
    public static string BinCheckPath => "/payment/bin/check";
    public static string GetBinCheckEndpoint(bool testMode) => GetBaseUrl(testMode) + BinCheckPath;

    // Installment Rates
    public static string InstallmentRatesPath => "/payment/iyzipos/installment";
    public static string GetInstallmentRatesEndpoint(bool testMode) => GetBaseUrl(testMode) + InstallmentRatesPath;

    // Query Payment
    public static string PaymentDetailsPath => "/payment/detail";
    public static string GetPaymentDetailsEndpoint(bool testMode) => GetBaseUrl(testMode) + PaymentDetailsPath;

    // Refund Payment
    public static string PaymentRefundPath => "/v2/payment/refund";
    public static string GetPaymentRefundEndpoint(bool testMode) => GetBaseUrl(testMode) + PaymentRefundPath;

    // Cancel Payment
    public static string PaymentCancelPath => "/payment/cancel";
    public static string GetPaymentCancelEndpoint(bool testMode) => GetBaseUrl(testMode) + PaymentCancelPath;

    // NON3D Payment
    public static string PaymentNon3DPath => "/payment/auth";
    public static string GetPaymentNon3DEndpoint(bool testMode) => GetBaseUrl(testMode) + PaymentNon3DPath;

    // 3D Secure Payment Initialization
    public static string Payment3DInitPath => "/payment/3dsecure/initialize";
    public static string GetPayment3DInitEndpoint(bool testMode) => GetBaseUrl(testMode) + Payment3DInitPath;

    // 3D Secure Payment 
    public static string Payment3DPath => "/payment/3dsecure/auth";
    public static string GetPayment3DEndpoint(bool testMode) => GetBaseUrl(testMode) + Payment3DPath;

}