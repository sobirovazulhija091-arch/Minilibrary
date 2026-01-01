using System.ComponentModel;
using Dapper;
using Domain;
using Infrastructure.Date;

namespace Infrastructure;

public class AuthourService : IAuthourService
{
     private readonly ApplicationDbContext _context;
    public AuthourService (ApplicationDbContext context)
    {
        _context = context;
    }
    public void AddAuthor(Author author)
    {
        var conn=_context.Connection();
        conn.Open();
        var query ="insert into authors(fullname,birthyear,description) values(@fullname,@birthyear,@description)";
        conn.Execute(query,new{fullname=author.FullName,birthyear=author.BirthYear,description=author.Description}); 
    }
    public string DeleteAuthor(int authorid)
    {
       var conn=_context.Connection();
        conn.Open();
        var query ="delete * authors where id=@Authorid";
       var res = conn.Execute(query,new{Authorid=authorid}); 
       return res==0? "can not delete" : "Deleted!";
    }
    public List<Author> GetAuthor()
    {
         var conn=_context.Connection();
        conn.Open();
        var query ="select * from authors";
        return  conn.Query<Author>(query).ToList(); 
    } 
    public Author GetAuthorById(int authorid)
    {
        using var conn = _context.Connection();
        conn.Open();
        var query ="select * from authors where id=@Authorid";
        return conn.QueryFirstOrDefault<Author>(query,new{Authorid=authorid});
    }
    public string UpdateAuthor(int authorid, string description)
    {
         using var conn = _context.Connection();
         var query ="update authors set description=@Description where id=@Authorid";
         var res = conn.Execute(query,new{Description=description,Authorid=authorid});
           return res==0? "Can not update" : "updated";
    }       
}
