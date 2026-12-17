using BRBelektro.Data;
using BRBelektro.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BRBelektro.Tests.Repositories;

public class InquiryRepositoryTests
{
    // Create a separate database for every test
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private Inquiry CreateInquiry()
    {
        return new Inquiry
        {
            Name = "Test Customer",
            Epost = "test@example.com",
            Telefon = 91234567,
            Dato = new DateOnly(2026, 12, 6),
            Status = "Ny",
            Betaling = false,
            Beskrivelse = "Test inquiry"
        };
    }

    [Fact]
    public async Task Create_ShouldSaveInquiry()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        // Act
        await repository.Create(inquiry);

        // Assert
        var saved = await context.Inquiries.FindAsync(inquiry.Id);

        Assert.NotNull(saved);
        Assert.Equal("Test Customer", saved.Name);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllInquiries()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);

        await repository.Create(CreateInquiry());
        await repository.Create(CreateInquiry());

        var results = await repository.GetAll();

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task GetAll_WhenEmpty_ShouldReturnEmptyList()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);

        var results = await repository.GetAll();

        Assert.Empty(results);
    }

    [Fact]
    public async Task GetById_ShouldReturnCorrectInquiry()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        await repository.Create(inquiry);

        var result = await repository.GetById(inquiry.Id);

        Assert.NotNull(result);
        Assert.Equal(inquiry.Id, result.Id);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ShouldReturnNull()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);

        var result = await repository.GetById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_ShouldModifyInquiry()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        await repository.Create(inquiry);

        var updated = CreateInquiry();
        updated.Name = "Updated Customer";
        updated.Status = "Fullført";
        updated.Betaling = true;

        var result = await repository.Update(inquiry.Id, updated);

        context.ChangeTracker.Clear();

        var saved = await context.Inquiries.FindAsync(inquiry.Id);

        Assert.True(result);
        Assert.NotNull(saved);
        Assert.Equal("Updated Customer", saved.Name);
        Assert.Equal("Fullført", saved.Status);
        Assert.True(saved.Betaling);
    }

    [Fact]
    public async Task Update_WhenNotFound_ShouldReturnFalse()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);

        var result = await repository.Update(999, CreateInquiry());

        Assert.False(result);
    }

    [Fact]
    public async Task Update_WithoutChanges_ShouldReturnTrue()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        await repository.Create(inquiry);

        var result = await repository.Update(
            inquiry.Id,
            CreateInquiry()
        );

        Assert.True(result);
    }

    [Fact]
    public async Task Delete_ShouldRemoveInquiry()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        await repository.Create(inquiry);

        await repository.Delete(inquiry.Id);

        var result = await context.Inquiries.FindAsync(inquiry.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_WhenNotFound_ShouldNotThrow()
    {
        using var context = CreateContext();
        var repository = new InquiryRepository(context);

        var exception = await Record.ExceptionAsync(
            () => repository.Delete(999)
        );

        Assert.Null(exception);
    }
}