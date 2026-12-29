using System.Data;

namespace SampleUnitOfWork;

public interface IMySqlConnectionFactory
{
    public IDbConnection Connection { get; }
}
