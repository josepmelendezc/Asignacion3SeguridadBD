using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Initialize Database on startup
try
{
    Console.WriteLine("Connecting to master DB to initialize schema...");
    using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();
    
    var initDbSql = @"
        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'VulnerableDb')
        BEGIN
            CREATE DATABASE VulnerableDb;
        END;
    ";
    using (var cmd = new SqlCommand(initDbSql, conn)) { await cmd.ExecuteNonQueryAsync(); }

    var useDbSql = "USE VulnerableDb;";
    using (var cmd = new SqlCommand(useDbSql, conn)) { await cmd.ExecuteNonQueryAsync(); }

    var createTableSql = @"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
        BEGIN
            CREATE TABLE Users (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Username NVARCHAR(50),
                Password NCHAR(50),
                SecretInfo NVARCHAR(200)
            );
            INSERT INTO Users (Username, Password, SecretInfo) VALUES ('admin', 'supersecret123!', 'The launch codes are 0000');
            INSERT INTO Users (Username, Password, SecretInfo) VALUES ('user1', 'password', 'Just a regular user');
        END
    ";
    using (var cmd = new SqlCommand(createTableSql, conn)) { await cmd.ExecuteNonQueryAsync(); }
    Console.WriteLine("Database initialized successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error initializing database: {ex.Message}");
}


// The vulnerable endpoint!
app.MapGet("/api/login", async (string? username, string? password) =>
{
    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) 
    {
        return Results.BadRequest(new { error = "Please provide both username and password parameters in the URL." });
    }

    // Modify connection string to use the VulnerableDb
    var dbConnectionString = connectionString!.Replace("Database=master", "Database=VulnerableDb");
    
    using var conn = new SqlConnection(dbConnectionString);
    await conn.OpenAsync();

    // VULNERABILITY: Directly concatenating user input into the SQL query
    string query = $"SELECT Username, SecretInfo FROM Users WHERE Username = '{username}' AND Password = '{password}'";
    
    using var cmd = new SqlCommand(query, conn);
    
    try 
    {
        using var reader = await cmd.ExecuteReaderAsync();
        var results = new List<object>();
        while (await reader.ReadAsync())
        {
            results.Add(new { 
                Username = reader.GetString(0), 
                SecretInfo = reader.GetString(1) 
            });
        }
        
        if (results.Count > 0)
        {
            return Results.Ok(results);
        }
        
        // Return 200 OK with an empty array instead of 401 Unauthorized
        // This prevents sqlmap from bailing out early due to authentication errors
        return Results.Ok(new object[] { });
    }
    catch (Exception ex)
    {
        // Return errors directly with 200 OK to help expose the vulnerability 
        // via error-based SQLi without triggering sqlmap's HTTP error detection
        return Results.Ok(new { error = ex.Message, executedQuery = query });
    }
});

app.Run();
