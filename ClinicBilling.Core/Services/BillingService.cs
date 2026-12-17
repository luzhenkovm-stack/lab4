using ClinicBilling.Core.Interfaces;
using ClinicBilling.Core.Models;
using ClinicBilling.Core.Validation;

namespace ClinicBilling.Core.Services;

public class BillingService
{
    private readonly IInsuranceCalculator _insuranceCalculator;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IOrderRepository _repository;

    public BillingService(
        IInsuranceCalculator insuranceCalculator,
        IPaymentGateway paymentGateway,
        IOrderRepository repository)
    {
        _insuranceCalculator = insuranceCalculator ?? throw new ArgumentNullException(nameof(insuranceCalculator));
        _paymentGateway = paymentGateway ?? throw new ArgumentNullException(nameof(paymentGateway));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public BillingReceipt Checkout(PatientOrder? order)
    {
        OrderValidator.Validate(order);

        decimal baseSum = 0m;
        for (int i = 0; i < order!.ServicePrices.Count; i++)
        {
            baseSum += order.ServicePrices[i];
        }

        if (order.IsUrgent)
        {
            baseSum *= 1.2m;
        }

        decimal coverage = _insuranceCalculator.CalculateCoverage(baseSum, order.PolicyType);
        decimal toPay = Math.Max(0m, baseSum - coverage);

        if (toPay > 0m)
        {
            bool paid = _paymentGateway.ProcessPayment(order.OrderId, toPay);
            if (!paid)
                throw new InvalidOperationException("Ошибка проведения платежа через платёжный шлюз.");
        }

        var receipt = new BillingReceipt
        {
            OrderId = order.OrderId,
            BaseAmount = baseSum,
            InsuranceDiscount = coverage,
            FinalAmount = toPay,
            Status = toPay == 0m ? "CoveredByInsurance" : "Paid"
        };

        _repository.SaveReceipt(receipt);
        return receipt;
    }
}
