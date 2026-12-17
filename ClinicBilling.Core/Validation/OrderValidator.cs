using ClinicBilling.Core.Models;

namespace ClinicBilling.Core.Validation;

public static class OrderValidator
{
    public static void Validate(PatientOrder? order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order), "Заказ пациента не может быть null.");

        if (string.IsNullOrWhiteSpace(order.PatientFullName))
            throw new ArgumentException("Не указано ФИО пациента.", nameof(order));

        if (order.ServicePrices == null || order.ServicePrices.Count == 0)
            throw new InvalidOperationException("Список медицинских услуг пуст.");

        foreach (var price in order.ServicePrices)
        {
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(order), "Стоимость услуги должна быть положительной.");
        }
    }
}
