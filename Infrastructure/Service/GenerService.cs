
using System.Data;
using Dapper;
using Infrastructure.Date;

public class GenerService : IGenerService
{
    private readonly ApplicationDbContext _context;
    public GenerService (ApplicationDbContext context)
    {
        _context=context;
    }
    public void AddGener(Gener gener)
    {
        using var conn = _context.Connection();
        var query = "insert into geners(name, description) vaules(@name,@description)";
        conn.Execute(query,new{name=gener.Name,description=gener.Description});
    }
    public string DeleteGener(int generid)
    {
        using var conn = _context.Connection();
        var query="delete from geners where id=@Generid";
        var res = conn.Execute(query,new{Generid=generid});
        return res==0? "Can not delete" : "Deleted";
    }

    public List<Gener> GetGener()
    {
         using var conn = _context.Connection();
        var query="select * from geners";
         return conn.Query<Gener>(query).ToList();
    }

    public Gener GetGenerById(int generid)
    {
         using var conn = _context.Connection();
        var query="select * from geners where id=@Generid";
        return conn.QueryFirstOrDefault<Gener>(query,new{Generid=generid});   
    }

    public string UpdateGener(int generid, string name)
    {
         using var conn = _context.Connection();
        var query="update geners set name=@Name where id=@Generid";
        var res = conn.Execute(query,new{Name=name,Generid=generid});
        return res==0? "Can not update" : "Updated";
    }
}