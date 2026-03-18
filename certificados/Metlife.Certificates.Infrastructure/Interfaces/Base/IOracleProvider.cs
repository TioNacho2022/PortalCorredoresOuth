using System.Data;

namespace Metlife.Certificates.Infrastructure;

public interface IOracleProvider
{
  Task<IEnumerable<T>> LoadDataAsync<T, U>(string sql, U parameters, CommandType type, string connection);
  Task<int> SaveDataAsync<U>(string sql, U parameters, CommandType type, string connection);
  Task<T> LoadOneAsync<T, U>(string sql, U parameters, CommandType type, string connection);
}