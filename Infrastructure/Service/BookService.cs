
using System.Formats.Tar;
using Dapper;
using Infrastructure.Date;
using Microsoft.VisualBasic;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;
    public BookService (ApplicationDbContext context)
    {
        _context=context;
    }
    public void AddBook(Book book)
    {
      using var conn = _context.Connection();
      conn.Open();
      var query = "insert into books(title,page,publishyear,language) values(@title,@page,@publishyear,@language)";
      conn.Execute(query,new{title=book.Title,page=book.Page,publishyear=book.PublishedYear,language=book.Language});
    }
    public string DeleteBook(int bookid)
    {
        using var conn = _context.Connection();
        var query ="delete from books where id=@Bookid";
        var res =conn.Execute(query,new{Bookid=bookid});
          return res==0? "can not delete" : "Deleted!";
    }
    public List<Book> GetBook()
    {
        using var conn = _context.Connection();
        var query = "select * from books";
        return  conn.Query<Book>(query).ToList();
    }
    public Book GetBookById(int bookid)
    {
        using var conn = _context.Connection();
        var query = "select * from books where id=@Bookid";
        return conn.QueryFirstOrDefault<Book>(query,new{Bookid=bookid});
    }
    public string UpdateBook(int bookid, string language)
    {
        using var conn = _context.Connection();
        var query ="update books set language=@Language  where id=@Bookid";
        var res = conn.Execute(query,new{Language=language,Bookid=bookid});
        return  res==0? "Can not update" : "Updated";
    }
}
