using System.Threading.Tasks;
using Xunit;
using static EfTestingGuard.Tests.TestHelpers.EfTestingGuardAnalyzerVerifier<
    EfTestingGuard.Analyzers.AvoidMockingDbSetAnalyzer>;

namespace EfTestingGuard.Tests;

public class AvoidMockingDbSetAnalyzerTests
{
    [Fact]
    public async Task Reports_when_DbSet_is_mocked()
    {
        var source = """
using Microsoft.EntityFrameworkCore;
using Moq;

public class User
{
}

public class MyTests
{
    public void Test()
    {
        var mockSet = [|new Mock<DbSet<User>>()|];
    }
}
""";

        await VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task Does_not_report_for_non_DbSet_mock()
    {
        var source = """
using Moq;

public interface IUserService
{
}

public class MyTests
{
    public void Test()
    {
        var mockService = new Mock<IUserService>();
    }
}
""";

        await VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task Reports_when_fully_qualified_DbSet_is_mocked()
    {
        var source = """
using Moq;

public class User
{
}

public class MyTests
{
    public void Test()
    {
        var mockSet = [|new Mock<Microsoft.EntityFrameworkCore.DbSet<User>>()|];
    }
}
""";

        await VerifyAnalyzerAsync(source);
    }
}