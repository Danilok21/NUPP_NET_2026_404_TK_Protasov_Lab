using System;

namespace BoardGameRental.Common;

// Делегат для сповіщення про зміну контактів
public delegate void CustomerEmailChanged(RentalCustomer customer, string oldEmail);

public sealed class RentalCustomer : IIdentifiable
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FullName { get; init; }
    [System.Text.Json.Serialization.JsonInclude]
    public string Email { get; private set; }
    public string MemberNumber { get; init; }

    // Подія, на яку може підписатися консольний застосунок
    public event CustomerEmailChanged? EmailChanged;

    // Конструктор
    public RentalCustomer(string fullName, string email, string memberNumber)
    {
        FullName = fullName;
        Email = email;
        MemberNumber = memberNumber;
    }

    // Метод екземпляра, який викликає подію після зміни даних
    public void ChangeEmail(string newEmail)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newEmail);
        if (newEmail == Email)
        {
            return;
        }

        string oldEmail = Email;
        Email = newEmail;
        EmailChanged?.Invoke(this, oldEmail);
    }

    public static RentalCustomer CreateNew()
    {
        string number = Guid.NewGuid().ToString("N")[..10];
        return new RentalCustomer($"Клієнт {number}", $"renter-{number}@example.com", $"R-{number}");
    }
}
