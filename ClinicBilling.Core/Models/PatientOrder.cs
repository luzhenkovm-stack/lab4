namespace ClinicBilling.Core.Models;

public enum InsuranceType
{
    None,
    Oms,
    Dms
}

public class PatientOrder
{
    public Guid OrderId { get; set; } = Guid.NewGuid();
    public string PatientFullName { get; set; } = string.Empty;
    public InsuranceType PolicyType { get; set; }
    public List<decimal> ServicePrices { get; set; } = new();
    public bool IsUrgent { get; set; }
}

public class BillingReceipt
{
    public Guid OrderId { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal InsuranceDiscount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}
