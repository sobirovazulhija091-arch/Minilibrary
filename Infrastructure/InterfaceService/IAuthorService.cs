using Domain;
namespace Infrastructure;

public interface IAuthourService
{
    void AddAuthor(Author author);
    string UpdateAuthor(int authorid, string description);
    string DeleteAuthor(int authorid);
     List<Author> GetAuthor();
     Author GetAuthorById(int authorid);
}

