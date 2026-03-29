using BookManagerLibrary.BLL;
using System.Windows;
using System.Windows.Input;

namespace BookManagerLibrary
{
    public partial class ManagerWindow : Window
    {
        private ManagerService _managerService;

        public ManagerWindow()
        {
            InitializeComponent();
            _managerService = new ManagerService();
            LoadData();
        }

        private void LoadData()
        {
            // Load nhân viên
            dgEmployees.ItemsSource = _managerService.GetEmployees();

            // Load sách và danh mục
            dgBooks.ItemsSource = _managerService.GetAllBooks();
            cmbCategories.ItemsSource = _managerService.GetCategories();
        }

        // Tạo tài khoản Nhân viên
        private void btnCreateEmployee_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtEmpFullName.Text.Trim();
            string phone = txtEmpPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Vui lòng điền đủ các trường bắt buộc (*)", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string result = _managerService.CreateEmployee(username, password, fullName, phone);

            if (result == "Success")
            {
                MessageBox.Show("Tạo tài khoản Nhân viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                // Xóa form và load lại grid
                txtUsername.Clear(); txtPassword.Clear(); txtEmpFullName.Clear(); txtEmpPhone.Clear();
                dgEmployees.ItemsSource = _managerService.GetEmployees();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Nhập sách vào kho
        private void btnSaveBook_Click(object sender, RoutedEventArgs e)
        {
            string title = txtBookTitle.Text.Trim();
            string author = txtBookAuthor.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || cmbCategories.SelectedValue == null || string.IsNullOrWhiteSpace(txtAddQuantity.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtAddQuantity.Text, out int quantity))
            {
                MessageBox.Show("Số lượng nhập phải là một con số hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int categoryId = (int)cmbCategories.SelectedValue;
            string result = _managerService.SaveBookToInventory(title, author, categoryId, quantity);

            if (result == "Added")
            {
                MessageBox.Show("Đã thêm một đầu sách MỚI vào kho thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (result == "Updated")
            {
                MessageBox.Show("Sách đã tồn tại. Đã CỘNG DỒN thêm số lượng vào kho!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Xóa form và load lại lưới sách
            txtBookTitle.Clear();
            txtBookAuthor.Clear();
            txtAddQuantity.Clear();
            cmbCategories.SelectedIndex = -1;
            ResetBookFormUI(); // Gọi hàm reset giao diện nút bấm
            dgBooks.ItemsSource = _managerService.GetAllBooks();
        }

        // Các hàm xử lý giao diện cơ bản
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void txtBookTitle_LostFocus(object sender, RoutedEventArgs e)
        {
            string title = txtBookTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title)) return;

            // Gọi BLL tìm sách
            var existingBook = _managerService.GetBookByTitle(title);

            if (existingBook != null)
            {
                // Tự động điền dữ liệu
                txtBookAuthor.Text = existingBook.Author;
                cmbCategories.SelectedValue = existingBook.CategoryId;

                // Đổi UX/UI sang chế độ CẬP NHẬT (Màu cam)
                btnSaveBook.Content = "CẬP NHẬT SỐ LƯỢNG";
                btnSaveBook.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#F57C00");
            }
            else
            {
                // Nếu không thấy (Sách mới), trả UX/UI về chế độ THÊM MỚI (Màu xanh lá)
                ResetBookFormUI();
            }
        }

        // Viết một hàm nhỏ để reset lại giao diện nút bấm cho gọn
        private void ResetBookFormUI()
        {
            btnSaveBook.Content = "LƯU VÀO KHO";
            btnSaveBook.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#2E7D32");
        }
    }
}