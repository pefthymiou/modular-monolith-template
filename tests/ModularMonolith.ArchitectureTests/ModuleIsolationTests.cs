using System.Reflection;
using Modules.Catalog;
using Modules.Ordering;

namespace ModularMonolith.ArchitectureTests;

/// <summary>
/// Modules may only depend on each other's Contracts assembly, never on each other's main assembly.
/// This is what actually enforces the modular monolith boundary - not just convention.
/// </summary>
public class ModuleIsolationTests
{
    [Fact]
    public void Catalog_Should_Only_Depend_On_Orderings_Contracts_Assembly()
    {
        AssemblyName[] referenced = typeof(CatalogModule).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(referenced, a => a.Name == "Modules.Ordering");
        Assert.Contains(referenced, a => a.Name == "Modules.Ordering.Contracts");
    }

    [Fact]
    public void Ordering_Should_Only_Depend_On_Catalogs_Contracts_Assembly()
    {
        AssemblyName[] referenced = typeof(OrderingModule).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(referenced, a => a.Name == "Modules.Catalog");
        Assert.Contains(referenced, a => a.Name == "Modules.Catalog.Contracts");
    }
}
