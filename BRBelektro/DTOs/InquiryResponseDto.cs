namespace BRBelektro.DTOs;

public class InquiryResponseDto
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Epost { get; set; }

    public int? Telefon { get; set; }

    public DateOnly? Dato { get; set; }

    public string? Status { get; set; }

    public bool? Betaling { get; set; }

    public string? Beskrivelse { get; set; }
}