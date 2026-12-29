using SampleUnitOfWork.Services.Todos.Add;
using SampleUnitOfWork.Services.Todos.GetById;
using SampleUnitOfWork.Services.Todos.Query;
using SampleUnitOfWork.Services.Todos.Update;
using SampleUnitOfWork.Services.Todos.UpdateRollback;
using Microsoft.Extensions.DependencyInjection;

namespace SampleUnitOfWork.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddEasyUnitOfWorkServices(this IServiceCollection services)
	=> services.AddTransient<ITodoAddService, TodoAddService>()
		.AddTransient<ITodoGetByIdService, TodoGetByIdService>()
		.AddTransient<ITodoQueryService, TodoQueryService>()
		.AddTransient<ITodoUpdateService, TodoUpdateService>()
		.AddTransient<ITodoUpdateRollbackService, TodoUpdateRollbackService>();
}
