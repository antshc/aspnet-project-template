using Api.Users.Application.Payload;

namespace Api.Users.Application.Queries;

internal class UserQuery : IUserQuery
{
    public Task<IReadOnlyCollection<GetUserDto>> GetAll(CancellationToken cancellationToken) => throw new NotImplementedException();

    public Task<GetUserDto> GetById(int id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
