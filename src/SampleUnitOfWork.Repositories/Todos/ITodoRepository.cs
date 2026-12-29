using SampleUnitOfWork.Repositories.Todos.Dtos;
using SampleUnitOfWork.Repositories.Todos.Params;

namespace SampleUnitOfWork.Repositories.Todos;

public interface ITodoRepository
{
    ValueTask AddAsync(TodoAddParam param, CancellationToken cancellationToken = default);

    ValueTask UpdateAsync(TodoUpdateParam param, CancellationToken cancellationToken = default);
    IAsyncEnumerable<TodoDto> GetAllAsync(CancellationToken cancellationToken = default);
    ValueTask<TodoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
