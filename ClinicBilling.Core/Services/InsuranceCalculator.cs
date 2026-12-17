using ClinicBilling.Core.Interfaces;
using ClinicBilling.Core.Models;

namespace ClinicBilling.Core.Services;

public class InsuranceCalculator : IInsuranceCalculator
{
    public decimal CalculateCoverage(decimal totalAmount, InsuranceType policyType)
    {
        if (totalAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalAmount), "Сумма не может быть отрицательной.");

        return policyType switch
        {
            InsuranceType.Oms => totalAmount * 1.0m,
            InsuranceType.Dms => totalAmount * 0.8m,
            InsuranceType.None => 0m,
            _ => throw new ArgumentOutOfRangeException(nameof(policyType), "Неизвестный тип полиса.")
        };
    }
}
