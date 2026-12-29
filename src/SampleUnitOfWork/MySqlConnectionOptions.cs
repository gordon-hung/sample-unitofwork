namespace SampleUnitOfWork;

public record MySqlConnectionOptions
{
    public string ConnectionString { get; set; } = default!;
}
