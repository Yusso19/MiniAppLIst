namespace MiniAppLIst
{
    using MiniAppLIst.Interface;
    using MiniAppLIst.Models;
    //using MiniAppLIst.Services;
    using MiniAppList.Utils.Enums;
    using MiniAppList.Utils.Exceptions;
    using System;
    using System.Collections.Generic;
    using MiniAppLIst.Practice.Service;
    using MiniAppLIst.Practice.Models;

    internal class Program
    {
        static void Main(string[] args)
        {
            //User user1 = new User("Yusuf", "ytm@mail.ru", Roles.Admin);
            //User user2 = new User("Ali", "krm@mail.ru", Roles.Member);
            //User user3 = new User("Veli", "gus@mail.ru", Roles.Member);
           // Console.WriteLine(user1.ToString());
            



            LibraryManager libraryManager = new LibraryManager();
            libraryManager.AddBook(new Book("Book1", "Author1", 100));
            libraryManager.AddBook(new Book("Book2", "Author2", 200));
            libraryManager.AddBook(new Book("Book3", "Author3", 300));


            libraryManager.EditBookName(1, "NewBook1");
            //libraryManager.DeleteBookById(2);
            foreach (Book book in libraryManager.GetAllBooks())
            {
                Console.WriteLine(book);
            }
            //foreach (Book book in libraryManager.FilterByPageCount(60,340))
            //{
            //    Console.WriteLine(book);
            //}
            

        }
    }
}