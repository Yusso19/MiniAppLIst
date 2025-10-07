using MiniAppLIst.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniAppLIst.Practice.Models
{
    internal class Book : IEntity
    {
        private static int _id; // Статическое поле для автоинкремента

        public int Id { get; }
        public string Name { get; set; }
        public string AuthorName { get; set; }
        public int PageCount { get; set; }
        public bool IsDelete { get; set; }

        public Book(string name, string authorName, int pageCount)
        {
            Id = ++_id;
            Name = name;
            AuthorName = authorName;
            PageCount = pageCount;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, AuthorName: {AuthorName}, PageCount: {PageCount}, IsDelete: {IsDelete}";
        }
    }
}
