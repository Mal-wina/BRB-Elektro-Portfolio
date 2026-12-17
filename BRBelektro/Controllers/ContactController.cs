using BRBelektro.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{ 
    private readonly EmailService _emailService;
    private readonly InquiryRepository _repository;
    private readonly ILogger<ContactController> _logger;

    private readonly IConfiguration _configuration;

    public ContactController(
        InquiryRepository repository,
        EmailService emailService,
        ILogger<ContactController> logger,
        IConfiguration configuration)
    {
        _repository = repository;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost]
    [EnableRateLimiting("ContactForm")]
    public async Task<IActionResult> Send([FromBody] ContactRequest request)
    {
        await _repository.Create(new Inquiry
        {
            Name = request.Name,
            Epost = request.Email,
            Beskrivelse = request.Message,
            Telefon = request.PhoneNumber,
            Dato = DateOnly.FromDateTime(DateTime.Now),
            Status = "Ny",
            Betaling = false
        });
        if (_configuration.GetValue<bool>("Email:Enabled"))
        {
            try 
            {
                await _emailService.SendEmails(request.Email, request.Name, request.Message);
            } 
            catch (Exception ex)
            {
                _logger.LogError(
                "Inquiry was saved, but email delivery failed. Exception type: {ExceptionType}",
                ex.GetType().Name
                );
            }
        }
            
            return Ok(new {message = "Sent successfully"});
        }
    }


public class ContactRequest
{
    [Required]
    [StringLength(100, MinimumLength =2)]
    public string Name {get; set;} = "";

    [Required]
    [EmailAddress]
    [StringLength(254)]
   public string Email {get; set;} = "";

    [Required]
    [StringLength(3000, MinimumLength =5)]
   public string Message {get; set;}  = "";

   [Range(10000000, 99999999)]
   public int PhoneNumber {get; set;}
}