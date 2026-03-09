using System;

namespace Tests.SharedKernel.Api.Application;

public interface IIdGenerator
{
    Guid New();
}

public class IdGenerator : IIdGenerator
{
    public Guid New() => Guid.NewGuid();
}
