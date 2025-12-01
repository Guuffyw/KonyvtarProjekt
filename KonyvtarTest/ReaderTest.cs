using KonyvtarProjekt;
using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class ReaderServiceTests
{
    private ProjektContext GetInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<ProjektContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new ProjektContext(options);
    }

    [Fact]
    public async Task AddReader_Should_AddReader()
    {
        using var context = GetInMemoryDb("Reader_Add");
        var service = new ReaderService(new NullLogger<ReaderService>(), context);

        var reader = new Readers
        {
            Name = "John Doe",
            Address = "123 Street",
            Date = DateTime.Now
        };
        await service.AddReader(reader);

        var dbReader = await context.Readers.FirstOrDefaultAsync();
        Assert.NotNull(dbReader);
        Assert.Equal("John Doe", dbReader.Name);
        Assert.Equal("123 Street", dbReader.Address);
    }

    [Fact]
    public async Task DeleteReader_Should_RemoveReader()
    {
        using var context = GetInMemoryDb("Reader_Delete");
        context.Readers.Add(new Readers { Name = "ToDelete", Address = "Address", Date = DateTime.Now });
        await context.SaveChangesAsync();

        var service = new ReaderService(new NullLogger<ReaderService>(), context);
        var reader = await context.Readers.FirstAsync();
        await service.DeleteReader(reader.id);

        Assert.Empty(await context.Readers.ToListAsync());
    }

    [Fact]
    public void Validation_Should_Fail_On_Whitespace()
    {
        var reader = new Readers { Name = "   ", Address = "   ", Date = DateTime.Now };
        var results = new List<ValidationResult>();
        var context = new ValidationContext(reader);

        var isValid = Validator.TryValidateObject(reader, context, results, true);

        Assert.False(isValid);
        Assert.Equal(2, results.Count); // Name, Address
    }
}
