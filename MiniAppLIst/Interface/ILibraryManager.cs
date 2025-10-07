using MiniAppLIst.Practice.Models;

namespace MiniAppLIst.Practice.Interface
{
    internal interface ILibraryManager
    {

        void AddBook(Book book);
        void DeleteBookById(int? id);
        void EditBookName(int? id, string newName);
        List<Book> FilterByPageCount(int minPageCount, int maxPageCount);
        List<Book> GetAllBooks();
        Book GetBookById(int? id);
    }
}