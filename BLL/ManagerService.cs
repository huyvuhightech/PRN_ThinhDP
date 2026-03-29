using BookManagerLibrary.Entities;
using BookManagerLibrary.DAL;
using System.Collections.Generic;

namespace BookManagerLibrary.BLL
{
    public class ManagerService
    {
        private ManagerDal _dal = new ManagerDal();

        public List<User> GetEmployees() => _dal.GetEmployees();
        public List<Book> GetAllBooks() => _dal.GetAllBooks();
        public List<Category> GetCategories() => _dal.GetCategories();

        public string CreateEmployee(string username, string password, string fullName, string phone)
        {
            if (_dal.IsUsernameExists(username)) return "Tên đăng nhập đã tồn tại!";

            User newEmp = new User
            {
                Username = username,
                Password = password,
                FullName = fullName,
                Phone = phone,
                RoleId = 2, // 2 = Employee
                IsActive = true
            };

            _dal.AddEmployee(newEmp);
            return "Success";
        }

        // Thêm hàm này vào dưới hàm GetCategories()
        public Book? GetBookByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return null;
            return _dal.GetBookByTitle(title);
        }
        public string SaveBookToInventory(string title, string author, int categoryId, int quantity)
        {
            if (quantity <= 0) return "Số lượng nhập phải lớn hơn 0!";

            var existingBook = _dal.FindBookExact(title, author);

            if (existingBook != null)
            {
                // Nếu sách đã có, cập nhật số lượng
                _dal.UpdateBookQuantity(existingBook, quantity);
                return "Updated"; // Trả về Updated để UI biết
            }
            else
            {
                // Nếu sách mới hoàn toàn, tạo mới
                Book newBook = new Book
                {
                    Title = title,
                    Author = author,
                    CategoryId = categoryId,
                    TotalCopies = quantity,
                    AvailableCopies = quantity
                };
                _dal.AddNewBook(newBook);
                return "Added"; // Trả về Added để UI biết
            }
        }
    }
}