using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;

namespace AddressesManager;

public class DbContext
{
    private readonly string _connectionString;

    public DbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<AddressDto?>? GetAddresses()
    {
        using var db = new SqliteConnection(_connectionString);
        db.Open();
        
        var sql = "SELECT id, name, address FROM view_address";
        using var command = db.CreateCommand();
        command.CommandText = sql;
        var reader = command.ExecuteReader();
        
        if (!reader.HasRows) yield return null;

        while (reader.Read())
        {
            yield return new AddressDto()
            {
                Id = reader.GetInt32("id"),
                Name= reader.GetString("name"),
                Address = reader.GetString("address")
            };
        }
    }

    //TODO выделить в отдельный класс
    public bool Insert(AddressDto address)
    {
        //TODO Добавить проверку на дубликаты
        
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        const string sqlAddress = "INSERT INTO table_addresses(address) VALUES (@value)";
        using (var command = new SqliteCommand(sqlAddress, db))
        {
            command.Parameters.AddWithValue("@value", address.Address);
            command.ExecuteNonQuery();
        }
        
        const string sqlPerson ="INSERT INTO table_persons(name) VALUES(@value);";
        using (var command = new SqliteCommand(sqlPerson, db))
        {
            command.Parameters.AddWithValue("@value", address.Name);
            command.ExecuteNonQuery();
        }
        
        //TODO Сделать транзакцию
        
        return true; //FIXME
    }
}