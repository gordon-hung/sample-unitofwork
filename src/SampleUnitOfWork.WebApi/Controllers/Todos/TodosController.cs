using SampleUnitOfWork.Services.Todos.Add;
using SampleUnitOfWork.Services.Todos.GetById;
using SampleUnitOfWork.Services.Todos.Update;
using SampleUnitOfWork.Services.Todos.UpdateRollback;
using SampleUnitOfWork.WebApi.Controllers.Todos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace SampleUnitOfWork.WebApi.Controllers.Todos;

[Route("api/[controller]")]
[ApiController]
public class TodosController : ControllerBase
{
	[HttpPost("Add")]
	public ValueTask AddAsync(
		[FromServices] ITodoAddService service,
		[FromBody] TodoAddRequest request)
		=> service.CommandAsync(request, HttpContext.RequestAborted);

	[HttpGet("{id}")]
	[ProducesResponseType<TodoGetByIdResponse>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<TodoGetByIdResponse>> GetByIdAsync(
		[FromServices] ITodoGetByIdService service,
		int id)
		=> await service.GetAsync(new TodoGetByIdRequest(id), HttpContext.RequestAborted).ConfigureAwait(false) is { } response
			? response
			: NotFound();

	[HttpPatch("{id}")]
	[ProducesResponseType<TodoUpdateResponse>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<TodoUpdateResponse>> UpdateAsync(
		[FromServices] ITodoUpdateService service,
		int id,
		[FromBody] TodoUpdateViewModel source)
		=> await service.CommandAsync(new TodoUpdateRequest(
			Id: id,
			Title: source.Title,
			Description: source.Description), HttpContext.RequestAborted).ConfigureAwait(false) is { } response
			? response
			: NotFound();

	[HttpPatch("{id}/Rollback")]
	[ProducesResponseType<TodoUpdateRollbackResponse>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<TodoUpdateRollbackResponse>> UpdateRollbackAsync(
		[FromServices] ITodoUpdateRollbackService service,
		int id,
		[FromBody] TodoUpdateRollbackViewModel source)
		=> await service.CommandAsync(new TodoUpdateRollbackRequest(
			Id: id,
			Title: source.Title,
			Description: source.Description), HttpContext.RequestAborted).ConfigureAwait(false) is { } response
			? response
			: NotFound();
}
