using BookManagerLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BookManagerLibrary.DAL
{
    public class UserDal
    {
        private readonly WpfLibraryDbContext _context;

        public UserDal()
        {
            _context = new WpfLibraryDbContext();
        }

        public User? GetUserByCredentials(string username, string password)
        {
            using (var context = new WpfLibraryDbContext())
            {
                // Thêm .Include(u => u.Role) để kéo luôn dữ liệu của bảng Role lên
                return context.Users
                              .Include(u => u.Role)
                              .FirstOrDefault(u => u.Username == username &&
                                                   u.Password == password &&
                                                   u.IsActive == true);
            }
        }
    }
}