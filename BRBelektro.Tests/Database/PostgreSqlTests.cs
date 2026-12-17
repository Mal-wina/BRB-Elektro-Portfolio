using BRBelektro.Data;
using BRBelektro.Models;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace BRBelektro.Tests.Database;

public class PostgreSqlTests
{
    private PostgreSqlContainer CreateContainer()
    {
        return new PostgreSqlBuilder("postgres:18-alpine")
            .WithDatabase("brbelektro_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .Build();
    }

    private AppDbContext CreateContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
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
            Dato = new DateOnly(2026, 12, 7),
            Status = "Ny",
            Betaling = false,
            Beskrivelse = "PostgreSQL integration test"
        };
    }

    [Fact]
    public async Task Migrations_ShouldApplySuccessfully()
    {
        await using var container = CreateContainer();

        await container.StartAsync();

        await using var context =
            CreateContext(container.GetConnectionString());

        await context.Database.MigrateAsync();

        var pendingMigrations = await context.Database
            .GetPendingMigrationsAsync();

        var appliedMigrations = await context.Database
            .GetAppliedMigrationsAsync();

        Assert.Empty(pendingMigrations);
        Assert.NotEmpty(appliedMigrations);

        Assert.True(await context.Database.CanConnectAsync());
    }

    [Fact]
    public async Task Repository_ShouldCompleteCrudWorkflow()
    {
        await using var container = CreateContainer();

        await container.StartAsync();

        await using var context =
            CreateContext(container.GetConnectionString());

        await context.Database.MigrateAsync();

        var repository = new InquiryRepository(context);
        var inquiry = CreateInquiry();

        // CREATE
        await repository.Create(inquiry);

        Assert.True(inquiry.Id > 0);

        context.ChangeTracker.Clear();

        // READ
        var saved = await repository.GetById(inquiry.Id);

        Assert.NotNull(saved);
        Assert.Equal("Test Customer", saved.Name);

        // UPDATE
        var updated = CreateInquiry();

        updated.Name = "Updated Customer";
        updated.Status = "Fullført";
        updated.Betaling = true;

        var result = await repository.Update(
            inquiry.Id, updated
        );

        Assert.True(result);

        context.ChangeTracker.Clear();

        var updatedInquiry =
            await repository.GetById(inquiry.Id);

        Assert.NotNull(updatedInquiry);
        Assert.Equal("Updated Customer", updatedInquiry.Name);
        Assert.Equal("Fullført", updatedInquiry.Status);
        Assert.True(updatedInquiry.Betaling);

        // DELETE
        await repository.Delete(inquiry.Id);

        context.ChangeTracker.Clear();

        var deleted =
            await repository.GetById(inquiry.Id);

        Assert.Null(deleted);
    }
}