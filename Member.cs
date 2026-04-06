using System;
using System.Collections.Generic;
using System.Text;

namespace KitabxanaSistemi.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Book> BorrowedBooks { get; set; }

        public Member(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
            BorrowedBooks = new List<Book>();

        }


        public void BorrowBook(Book book)
        {
            if (BorrowedBooks.Count >= 3)
            {
                Console.WriteLine("max 3 eded goture bilersiz");
                return;


            }

            BorrowedBooks.Add(book);
            Console.WriteLine($"Kitab goturuldu: {book.Title}");
        }

        public void ReturnBook(int bookId)
        {
            Book targetBook = null;

            foreach (var b in BorrowedBooks)
            {
                if (b.Id == bookId)
                {
                    targetBook = b;
                    break;
                }
            }

            if (targetBook != null)
            {
                BorrowedBooks.Remove(targetBook);
                Console.WriteLine($"Kitab geri tehvil verldi: {targetBook.Title}");

            }
        }


        

        public void DisplayBorrowedBooks()
        {
            if (BorrowedBooks.Count== 0)
            {
                Console.WriteLine("Borca kitab yoxdur");
                return;
            }

            foreach (var b in BorrowedBooks)
            {
                b.DisplayInfo();
            }
        }
    }
}

