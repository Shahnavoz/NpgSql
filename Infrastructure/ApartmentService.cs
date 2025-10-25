using System.Data;
using Domain;
using Npgsql;

public class ApartmentService : IApartment
{

    private readonly DbConnection _dbConnection;

    public ApartmentService()
    {
        string connString = "Host=localhost;Port=5432;Database=Apartment_db;Username=postgres;Password=shamina1234";
        _dbConnection = new DbConnection(connString);
    }
    public void AddApartment(Apartment apartment)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = @"Insert into Apartment (number,area,floorCount,flatCount,price) 
        values (@number,@area,@floorCount,@flatCount,@price)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("number", apartment.Number);
        cmd.Parameters.AddWithValue("area", apartment.Area);
        cmd.Parameters.AddWithValue("floorCount", apartment.FloorCount);
        cmd.Parameters.AddWithValue("flatCount", apartment.FlatCount);
        cmd.Parameters.AddWithValue("price", apartment.Price);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Apartment added!");
    }

    public void DeleteApartmentsByNumber(int number)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string delete = @"Delete from Apartment 
        where number=@number";
        using var cmd = new NpgsqlCommand(delete, conn);
        cmd.Parameters.AddWithValue("number", number);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine($"Aprtment with number {number} was deleted!");
    }

    public void ShowAllApartments()
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string select = "select * from apartment";
        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(select, conn);
        NpgsqlCommandBuilder builder = new NpgsqlCommandBuilder(adapter);
        DataSet ds = new DataSet();
        adapter.Fill(ds);


        DataTable table = ds.Tables[0];
        System.Console.WriteLine(table.TableName);

        foreach (DataColumn item in table.Columns)
        {
            System.Console.Write($"{item}\t");
        }
        System.Console.WriteLine();

        System.Console.WriteLine("*************************");

        foreach (DataRow item in table.Rows)
        {
            var cells = item.ItemArray;

            foreach (var cell in cells)
            {
                System.Console.Write($"{cell}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void ShowApartmentsByArea(int number)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        if (number < 48)
        {
            string select = @"Select * from Apartment
            where area<48";
            using var cmd = new NpgsqlCommand(select, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                System.Console.WriteLine($"Apartment №:{reader["number"]}, has {reader["flatCount"]} flats and {reader["floorCount"]} floors,Area: {reader["area"]}");
            }
        }
        else if (number > 48 && number < 60)
        {
            string select = @"Select * from Apartment
            where area>48 or area<60";
            using var cmd = new NpgsqlCommand(select, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                System.Console.WriteLine($"Apartment №:{reader["number"]}, has {reader["flatCount"]} flats and {reader["floorCount"]} floors.Area: {reader["area"]}");
            }

        }
        else if (number > 60 && number < 70)
        {
            string select = @"Select * from Apartment
            where area>60 or area<70";
            using var cmd = new NpgsqlCommand(select, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                System.Console.WriteLine($"Apartment №:{reader["number"]}, has {reader["flatCount"]} flats and {reader["floorCount"]} floors.Area: {reader["area"]}");
            }
        }
        else
        {
            string select = @"Select * from Apartment
            where area>70";
            using var cmd = new NpgsqlCommand(select, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                System.Console.WriteLine($"Apartment №:{reader["number"]}, has {reader["flatCount"]} flats and {reader["floorCount"]} floors.Area: {reader["area"]}");
            }
        }

    }

    public void UpdateApartmentsByPrice(double price,int apartmentId)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string update = @"Update apartment set price=@price where 
        id=@id";
        using var cmd = new NpgsqlCommand(update, conn);
        cmd.Parameters.AddWithValue("price", price);
        cmd.Parameters.AddWithValue("id", apartmentId);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine($"The price of Apartment with id {apartmentId} was updated");
    }
}
