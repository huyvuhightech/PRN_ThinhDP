using BookManagerLibrary.DAL;
using BookManagerLibrary.Entities;

namespace BookManagerLibrary.BLL
{
    public class UserService
    {
        private readonly UserDal _userDal;

        public UserService()
        {
            _userDal = new UserDal();
        }

        public User AuthenticateUser(string username, string password)
        {
            // Có thể thêm logic kiểm tra định dạng chuỗi, chống injection... ở đây
            return _userDal.GetUserByCredentials(username, password);
        }
    }
}