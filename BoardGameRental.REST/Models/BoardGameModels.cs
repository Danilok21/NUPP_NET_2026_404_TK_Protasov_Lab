using System.ComponentModel.DataAnnotations;

namespace BoardGameRental.REST.Models;

public sealed class BoardGameRequest : IValidatableObject
{
    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Required, Range(typeof(decimal), "1", "10000")]
    public decimal? DailyRate { get; set; }

    [Required, Range(0, 99)]
    public int? MinimumAge { get; set; }

    [Required, Range(1, 100)]
    public int? MinPlayers { get; set; }

    [Required, Range(1, 100)]
    public int? MaxPlayers { get; set; }

    [Required, Range(1, 1440)]
    public int? DurationMinutes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPlayers > MaxPlayers)
        {
            yield return new ValidationResult(
                "Максимальна кількість гравців має бути не меншою за мінімальну.",
                new[] { nameof(MaxPlayers) });
        }
    }
}

public sealed record BoardGameResponse(Guid Id, string Title, decimal DailyRate,
    int MinimumAge, int MinPlayers, int MaxPlayers, int DurationMinutes);
