using ClinicBilling.Core.Interfaces;
using ClinicBilling.Core.Models;
using ClinicBilling.Core.Services;
using ClinicBilling.Core.Validation;
using Moq;
using Xunit;

namespace ClinicBilling.Tests;

public class BillingTests
{
    private readonly Mock<IInsuranceCalculator> _calcMock = new();
    private readonly Mock<IPaymentGateway> _gatewayMock = new();
    private readonly Mock<IOrderRepository> _repoMock = new();

    [Fact]
    public void Constructor_NullDependencies_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new BillingService(null!, _gatewayMock.Object, _repoMock.Object));
        Assert.Throws<ArgumentNullException>(() => new BillingService(_calcMock.Object, null!, _repoMock.Object));
        Assert.Throws<ArgumentNullException>(() => new BillingService(_calcMock.Object, _gatewayMock.Object, null!));
    }

    [Fact]
    public void Validate_InvalidOrders_ThrowsExpectedExceptions()
    {
        Assert.Throws<ArgumentNullException>(() => OrderValidator.Validate(null));
        Assert.Throws<ArgumentException>(() => OrderValidator.Validate(new PatientOrder { PatientFullName = " " }));
        Assert.Throws<InvalidOperationException>(() => OrderValidator.Validate(new PatientOrder
        {
            PatientFullName = "Иванов И.И.",
            ServicePrices = new List<decimal>()
        }));
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderValidator.Validate(new PatientOrder
        {
            PatientFullName = "Иванов И.И.",
            ServicePrices = new List<decimal> { -500m }
        }));
    }

    [Theory]
    [InlineData(1000, InsuranceType.Oms, 1000)]
    [InlineData(1000, InsuranceType.Dms, 800)]
    [InlineData(1000, InsuranceType.None, 0)]
    public void InsuranceCalculator_ValidInputs_ReturnsExpectedCoverage(decimal sum, InsuranceType type, decimal expected)
    {
        var calculator = new InsuranceCalculator();
        var result = calculator.CalculateCoverage(sum, type);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void InsuranceCalculator_InvalidInputs_ThrowsOutOfRange()
    {
        var calculator = new InsuranceCalculator();
        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculateCoverage(-10m, InsuranceType.None));
        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculateCoverage(100m, (InsuranceType)99));
    }

    [Fact]
    public void Checkout_PaidOrderWithUrgency_ProcessesPaymentAndSavesReceipt()
    {
        var order = new PatientOrder
        {
            PatientFullName = "Петров П.П.",
            PolicyType = InsuranceType.Dms,
            ServicePrices = new List<decimal> { 1000m, 1500m },
            IsUrgent = true
        };

        _calcMock.Setup(c => c.CalculateCoverage(3000m, InsuranceType.Dms)).Returns(2400m);
        _gatewayMock.Setup(g => g.ProcessPayment(order.OrderId, 600m)).Returns(true);

        var service = new BillingService(_calcMock.Object, _gatewayMock.Object, _repoMock.Object);
        var receipt = service.Checkout(order);

        Assert.Equal(3000m, receipt.BaseAmount);
        Assert.Equal(2400m, receipt.InsuranceDiscount);
        Assert.Equal(600m, receipt.FinalAmount);
        Assert.Equal("Paid", receipt.Status);
        _repoMock.Verify(r => r.SaveReceipt(It.IsAny<BillingReceipt>()), Times.Once);
    }

    [Fact]
    public void Checkout_FullOmsCoverage_SkipsPaymentGateway()
    {
        var order = new PatientOrder
        {
            PatientFullName = "Сидорова А.А.",
            PolicyType = InsuranceType.Oms,
            ServicePrices = new List<decimal> { 2000m },
            IsUrgent = false
        };

        _calcMock.Setup(c => c.CalculateCoverage(2000m, InsuranceType.Oms)).Returns(2000m);

        var service = new BillingService(_calcMock.Object, _gatewayMock.Object, _repoMock.Object);
        var receipt = service.Checkout(order);

        Assert.Equal(0m, receipt.FinalAmount);
        Assert.Equal("CoveredByInsurance", receipt.Status);
        _gatewayMock.Verify(g => g.ProcessPayment(It.IsAny<Guid>(), It.IsAny<decimal>()), Times.Never);
        _repoMock.Verify(r => r.SaveReceipt(receipt), Times.Once);
    }

    [Fact]
    public void Checkout_PaymentDeclined_ThrowsInvalidOperationException()
    {
        var order = new PatientOrder
        {
            PatientFullName = "Смирнов К.В.",
            PolicyType = InsuranceType.None,
            ServicePrices = new List<decimal> { 1200m },
            IsUrgent = false
        };

        _calcMock.Setup(c => c.CalculateCoverage(1200m, InsuranceType.None)).Returns(0m);
        _gatewayMock.Setup(g => g.ProcessPayment(order.OrderId, 1200m)).Returns(false);

        var service = new BillingService(_calcMock.Object, _gatewayMock.Object, _repoMock.Object);

        Assert.Throws<InvalidOperationException>(() => service.Checkout(order));
        _repoMock.Verify(r => r.SaveReceipt(It.IsAny<BillingReceipt>()), Times.Never);
    }
}
