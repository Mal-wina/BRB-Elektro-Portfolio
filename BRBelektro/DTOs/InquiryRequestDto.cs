using System.ComponentModel.DataAnnotations;

namespace BRBelektro.DTOs;

public class InquiryRequestDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Epost { get; set; } = "";

    [Range(10000000, 99999999)]
    public int? Telefon { get; set; }

    public DateOnly? Dato { get; set; }

    [Required]
    [RegularExpression("^(Ny|Pågår|Fullført)$")]
    public string Status { get; set; } = "Ny";

    public bool Betaling { get; set; }

    [StringLength(3000)]
    public string? Beskrivelse { get; set; }
}