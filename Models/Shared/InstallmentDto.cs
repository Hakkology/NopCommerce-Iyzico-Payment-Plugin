using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico.Models.Shared;
public class InstallmentDto
{
    public string BankName { get; set; } = string.Empty;
    public List<InstallmentRate> Rates { get; set; } = new();
}

public class InstallmentRate
{
    public int InstallmentNumber { get; set; }
    public decimal Rate { get; set; }
}
