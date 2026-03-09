using Api.Users.Application.Payload;

namespace Api.Users.Application.Queries;

public interface IUserQuery
{
    Task<IReadOnlyCollection<GetUserDto>> GetAll(CancellationToken cancellationToken);

    Task<GetUserDto> GetById(int id, CancellationToken cancellationToken);
}
