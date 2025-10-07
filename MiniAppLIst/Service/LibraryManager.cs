using MiniAppLIst.Practice.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniAppLIst.Practice;
using MiniAppList.Utils.Exceptions;
using System.ComponentModel.DataAnnotations;
using MiniAppLIst.Practice.Interface;

namespace MiniAppLIst.Practice.Service
{
    internal class LibraryManager : ILibraryManager
    {
        public int Limit { get; set; } = 3;
        private List<Book> Books { get; set; }
        public LibraryManager()
        {
            Books = new();
        }
        public void AddBook(Book book)
        {
            if (Books.Count == Limit)
            {
                throw new CapacityLimitExceptions("Limit is full");
            }
            if (Books.Any(b => b.Name.ToLower() == book.Name.ToLower() && !b.IsDelete))
            {
                throw new AlreadyExistsException("This book already exists");
            }
            Books.Add(book);
            Console.WriteLine($"{book.Id} : Id book added");
        }
        public Book GetBookById(int? id)
        {
            if (id == null)
            {
                throw new NullReferenceException($"{id} : error empty");
            }
            var existBook = Books.FirstOrDefault(b => b.Id == id && !b.IsDelete);
            if (existBook == null)
            {
                throw new NotFoundException($"{id}: not found");
            }
            return existBook;
        }
        public List<Book> GetAllBooks() => Books.FindAll(b => !b.IsDelete);

        public void DeleteBookById(int? id)
        {
            var existBook = GetBookById(id);
            existBook.IsDelete = true;
            Console.WriteLine($"{id} : Id book deleted");
        }
        public void EditBookName(int? id, string newName)
        {
            var existBook = GetBookById(id);
            if (Books.Any(b => b.Name.ToLower() == newName.ToLower() && !b.IsDelete))
            {
                throw new AlreadyExistsException("This book already exists");
            }
            existBook.Name = newName;
            Console.WriteLine($"update olundu");
        }
        public List<Book> FilterByPageCount(int minPageCount, int maxPageCount)

           => Books.FindAll(b => b.PageCount >= minPageCount && b.PageCount <= maxPageCount && !b.IsDelete);




    }
}
