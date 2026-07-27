using Modules.Catalog;
using Modules.Ordering;
using NetArchTest.Rules;

namespace ModularMonolith.ArchitectureTests;

/// <summary>
/// Domain types must stay pure - no EF Core, no ASP.NET Core - so business rules never depend on
/// how they're persisted or exposed over HTTP.
/// </summary>
public class DomainPurityTests
{
    [Fact]
    public void Catalog_Domain_Should_Not_Depend_On_EfCore_Or_AspNetCore()
    {
        NetArchTest.Rules.TestResult result = Types.InAssembly(typeof(CatalogModule).Assembly)
            .That().ResideInNamespace("Modules.Catalog.Domain")
            .Should().NotHaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Ordering_Domain_Should_Not_Depend_On_EfCore_Or_AspNetCore()
    {
        NetArchTest.Rules.TestResult result = Types.InAssembly(typeof(OrderingModule).Assembly)
            .That().ResideInNamespace("Modules.Ordering.Domain")
            .Should().NotHaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
