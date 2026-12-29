using Dapper.ColumnMapper;
using SampleUnitOfWork.Repositories.Todos;
using SampleUnitOfWork.Repositories.Todos.Tables;
using Microsoft.Extensions.DependencyInjection;

namespace SampleUnitOfWork.Repositories.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddEasyUnitOfWorkRepositories(this IServiceCollection services)
		=> services
		.AddColumnTypeMapper()
		.AddTransient<ITodoRepository, TodoRepository>();

	private static IServiceCollection AddColumnTypeMapper(this IServiceCollection services)
	{
		ColumnTypeMapper.RegisterForTypes(typeof(TodoTable), typeof(TodoTable));

		return services;
	}
}