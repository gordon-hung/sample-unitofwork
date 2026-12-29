namespace SampleUnitOfWork.Services.Todos.Update;

public record TodoUpdateRequest(
    int Id,
    string Title,
    string Description);
