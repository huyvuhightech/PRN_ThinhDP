using BookManagerLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BookManagerLibrary.DAL
{
    public class ManagerDal
    {
        private WpfLibraryDbContext _context = new WpfLibraryDbContext();

        // --- NHÂN VIÊN ---
        public List<User> GetEmployees() => _context.Users.Where(u => u.RoleId == 2).ToList();

        public bool IsUsernameExists(string username) => _context.Users.Any(u => u.Username == username);

        public void AddEmployee(User emp)
        {
            _context.Users.Add(emp);
            _context.SaveChanges();
        }

        // --- SÁCH ---
        public List<Book> GetAllBooks() => _context.Books.Include(b => b.Category).ToList();

        public List<Category> GetCategories() => _context.Categories.ToList();

        public Book? FindBookExact(string title, string author)
        {
            // Tìm sách trùng tên và trùng tác giả (không phân biệt hoa thường)
            return _context.Books.FirstOrDefault(b => b.Title.ToLower() == title.ToLower() && b.Author.ToLower() == author.ToLower());
        }

        // Tìm sách nhanh bằng Tên để Fill dữ liệu (Bỏ qua hoa thường)
        public Book? GetBookByTitle(string title)
        {
            return _context.Books.FirstOrDefault(b => b.Title.ToLower() == title.ToLower());
        }
        public void AddNewBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBookQuantity(Book book, int addedQuantity)
        {
            // Cộng dồn vào cả Tổng số lượng và Số lượng sẵn có
            book.TotalCopies += addedQuantity;
            book.AvailableCopies += addedQuantity;
            _context.SaveChanges();
        }
    }
}