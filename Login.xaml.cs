using BookManagerLibrary.BLL;
using BookManagerLibrary.Entities;
using System.Windows;
using System.Windows.Input;

namespace BookManagerLibrary
{
    public partial class LoginWindow : Window
    {
        private readonly UserService _userService;

        public LoginWindow()
        {
            InitializeComponent();
            _userService = new UserService(); // Khởi tạo Service

            MaxHeight = SystemParameters.WorkArea.Height;
            MaxWidth = SystemParameters.WorkArea.Width;
            UpdateMaximizeButtonContent();
        }
        

        // Cho phép kéo thả cửa sổ khi click chuột vào vùng trống
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                ToggleMaximize();
                return;
            }

            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            ToggleMaximize();
        }

        private void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

            UpdateMaximizeButtonContent();
        }

        private void UpdateMaximizeButtonContent()
        {
            if (btnMaximize != null)
            {
                btnMaximize.Content = WindowState == WindowState.Maximized ? "❐" : "□";
            }
        }

        // Nút tắt ứng dụng
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Xử lý nút ĐĂNG NHẬP
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 1. Gọi truy vấn từ Database thông qua BLL
            User loggedInUser = _userService.AuthenticateUser(username, password);

            // 2. Kiểm tra kết quả
            if (loggedInUser != null)
            {
                // Giả định Entity Role của bạn có thuộc tính tên là RoleName
                string roleName = loggedInUser.Role?.RoleName;

                if (roleName == "Manager")
                {
                    ManagerWindow mgrWindow = new ManagerWindow();
                    mgrWindow.Show();
                }
                else if (roleName == "Employee")
                {
                    EmployeeWindow empWindow = new EmployeeWindow(loggedInUser);
                    empWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản của bạn chưa được thiết lập quyền hợp lệ!", "Lỗi phân quyền", MessageBoxButton.OK, MessageBoxImage.Error);
                    return; // Ngăn không cho đóng form login
                }

                this.Close(); // Đăng nhập thành công, đóng form Login
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}