using Npgsql;
namespace Infrastructure.Date;
public class ApplicationDbContext
{
     private readonly string connString = "Host=localhost;Port=5432;Database=MiniBook;Password=1234;";
     public NpgsqlConnection Connection ()=> new NpgsqlConnection(connString);
     
}