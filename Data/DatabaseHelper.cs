using System.Data;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace HomeTuitionConnect.Data
{
    public interface IDatabaseHelper
    {
        string ConnectionString { get; }
        SqliteConnection CreateConnection();
        Task<int> ExecuteNonQueryAsync(string sql, object? parameters = null, SqliteTransaction? transaction = null);
        Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, SqliteTransaction? transaction = null);
        Task<List<T>> QueryAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null);
        Task<T?> QuerySingleOrDefaultAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null);
    }

    public class DatabaseHelper : IDatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Data Source=HomeTuitionConnect.db;Foreign Keys=True;Cache=Shared;";
            EnsureDatabaseDirectoryExists(_connectionString);
        }

        private static void EnsureDatabaseDirectoryExists(string connectionString)
        {
            var csBuilder = new SqliteConnectionStringBuilder(connectionString);
            if (csBuilder.Mode == SqliteOpenMode.Memory ||
                string.IsNullOrWhiteSpace(csBuilder.DataSource) ||
                csBuilder.DataSource == ":memory:")
            {
                return;
            }

            var directory = Path.GetDirectoryName(csBuilder.DataSource);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public string ConnectionString => _connectionString;

        public SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
                using var pragmaCmd = connection.CreateCommand();
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }
            return connection;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, object? parameters = null, SqliteTransaction? transaction = null)
        {
            if (transaction != null)
            {
                using var cmd = transaction.Connection!.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                return await cmd.ExecuteNonQueryAsync();
            }
            else
            {
                using var conn = CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, SqliteTransaction? transaction = null)
        {
            if (transaction != null)
            {
                using var cmd = transaction.Connection!.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                var result = await cmd.ExecuteScalarAsync();
                return ConvertScalar<T>(result);
            }
            else
            {
                using var conn = CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                var result = await cmd.ExecuteScalarAsync();
                return ConvertScalar<T>(result);
            }
        }

        public async Task<List<T>> QueryAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null)
        {
            var results = new List<T>();
            using var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            AddParameters(cmd, parameters);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(map(reader));
            }

            return results;
        }

        public async Task<T?> QuerySingleOrDefaultAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null)
        {
            using var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            AddParameters(cmd, parameters);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return map(reader);
            }

            return default;
        }

        private static void AddParameters(SqliteCommand cmd, object? parameters)
        {
            if (parameters == null) return;

            if (parameters is IEnumerable<KeyValuePair<string, object?>> dict)
            {
                foreach (var kvp in dict)
                {
                    var paramName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;
                    cmd.Parameters.AddWithValue(paramName, kvp.Value ?? DBNull.Value);
                }
                return;
            }

            var properties = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in properties)
            {
                var value = prop.GetValue(parameters);
                var paramName = "@" + prop.Name;
                cmd.Parameters.AddWithValue(paramName, value ?? DBNull.Value);
            }
        }

        private static T? ConvertScalar<T>(object? value)
        {
            if (value == null || value is DBNull)
            {
                return default;
            }

            var targetType = typeof(T);
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            return (T)Convert.ChangeType(value, underlyingType);
        }
    }
}
