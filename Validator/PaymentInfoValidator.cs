using FluentValidation;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Payments.Iyzico.Validators
{
    public class PaymentInfoValidator : BaseNopValidator<IyzicoPaymentCardInfo>
    {
        public PaymentInfoValidator(ILocalizationService localizationService)
        {
            var cardholderName = Task.Run(async () => await localizationService.GetResourceAsync("Payment.CardholderName.Required")).Result;
            var cardNumber = Task.Run(async () => await localizationService.GetResourceAsync("Payment.CardNumber.Wrong")).Result;
            var cardCode = Task.Run(async () => await localizationService.GetResourceAsync("Payment.CardCode.Wrong")).Result;
            var expireMonth = Task.Run(async () => await localizationService.GetResourceAsync("Payment.ExpireMonth.Required")).Result;
            var expireYear = Task.Run(async () => await localizationService.GetResourceAsync("Payment.ExpireYear.Required")).Result;

            RuleFor(x => x.CardholderName)
                .NotEmpty()
                .WithMessage(cardholderName);

            RuleFor(x => x.CardNumber)
                .IsCreditCard()
                .WithMessage(cardNumber);

            RuleFor(x => x.CardCode)
                .Matches(@"^[0-9]{3,4}$")
                .WithMessage(cardCode);

            RuleFor(x => x.ExpireMonth)
                .NotEmpty()
                .WithMessage(expireMonth);

            RuleFor(x => x.ExpireYear)
                .NotEmpty()
                .WithMessage(expireYear);
        }
    }
}
