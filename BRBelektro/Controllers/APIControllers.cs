using System;
using System.Collections.Generic;
using System.Linq;
using BRBelektro.Data;
using BRBelektro.Models;
using Microsoft.EntityFrameworkCore;
using BRBelektro.DTOs;

    
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[AutoValidateAntiforgeryToken]
[Route("api/[controller]")]
public class InquiryController : ControllerBase
{
    private readonly InquiryRepository _repository;

    public InquiryController(InquiryRepository repository)
    {
        _repository = repository;
    }

    private static InquiryResponseDto ToResponseDto(Inquiry inquiry)
    {
        return new InquiryResponseDto
        {
            Id = inquiry.Id,
            Name = inquiry.Name,
            Epost = inquiry.Epost,
            Telefon = inquiry.Telefon,
            Dato = inquiry.Dato,
            Status = inquiry.Status,
            Betaling = inquiry.Betaling,
            Beskrivelse = inquiry.Beskrivelse
        };
    }

    // GET: api/inquiry
     [HttpGet]
    public async Task<ActionResult<List<InquiryResponseDto>>> GetAll()
    {
        var inquiries = await _repository.GetAll();

        return Ok(inquiries.Select(ToResponseDto).ToList());
    }

    // GET: api/inquiry/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Inquiry>> GetById(int id)
    {
        var inquiry = await _repository.GetById(id);

        if (inquiry == null)
            return NotFound();

        return Ok(ToResponseDto(inquiry));
    }

    // POST: api/inquiry
    [HttpPost]
    public async Task<ActionResult> Create(
        [FromBody] InquiryRequestDto request)
    {
        var inquiry = new Inquiry
        {
            Name = request.Name,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Beskrivelse = request.Beskrivelse,
            Dato = request.Dato,
            Status = request.Status,
            Betaling = request.Betaling
        };

        await _repository.Create(inquiry);

        return CreatedAtAction(
            nameof(GetById),
            new { id = inquiry.Id },
            ToResponseDto(inquiry)
        );
    }
    // PUT: api/inquiry/5
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(
        int id, [FromBody] InquiryRequestDto request)
    {
        var inquiry = new Inquiry
        {
            Name = request.Name,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Beskrivelse = request.Beskrivelse,
            Dato = request.Dato,
            Status = request.Status,
            Betaling = request.Betaling
        };

        var result = await _repository.Update(id, inquiry);

        if (!result)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/inquiry/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _repository.Delete(id);
        return NoContent();
    }
}