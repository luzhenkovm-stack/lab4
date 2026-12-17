using ClinicBilling.Core.Models;

namespace ClinicBilling.Core.Interfaces;

public interface IInsuranceCalculator
{
    decimal CalculateCoverage(decimal totalAmount, InsuranceType policyType);
}

public interface IPaymentGateway
{
    bool ProcessPayment(Guid orderId, decimal amount);
}

public interface IOrderRepository
{
    void SaveReceipt(BillingReceipt receipt);
}
