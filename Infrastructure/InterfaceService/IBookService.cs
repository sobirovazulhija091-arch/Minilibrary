public interface IBookService
{
     void AddBook(Book book);
    string UpdateBook(int bookid, string language);
    string DeleteBook(int bookid);
     List<Book> GetBook();
     Book GetBookById(int bookid);
}