using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico.Services;
public interface IIyzicoLocalizationService
{
    /// <summary>
    /// Delete all localizations.
    /// </summary>
    /// <returns></returns>
    Task IyzicoDeleteLocalizationAsync();

    /// <summary>
    /// Insert all localizations.
    /// </summary>
    /// <returns></returns>
    Task IyzicoInsertLocalizationAsync();
    
    /// <summary>
    /// Update the localization file for the purpose of localization.
    /// </summary>
    /// <returns></returns>
    Task IyzicoUpdateLocalizationAsync();
}
