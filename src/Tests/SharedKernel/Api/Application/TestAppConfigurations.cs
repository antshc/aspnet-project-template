using System.Collections.Generic;
using Tests.SharedKernel.Infrastructure;

namespace Tests.SharedKernel.Api.Application;

public class TestAppConfigurations(MsSqlDbContainerMock dbContainerFixtureMock)
{
    public virtual IDictionary<string, string> Get()
        => new Dictionary<string, string>() { { "ConnectionStrings:DefaultConnection", dbContainerFixtureMock.DbConnectionString } };
}
