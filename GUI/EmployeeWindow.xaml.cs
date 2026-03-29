using BookManagerLibrary.BLL;
using BookManagerLibrary.Entities;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Linq;

namespace BookManagerLibrary
{
    public partial class EmployeeWindow : Window
    {
        private User _currentUser;
        private LoanService _loanService;

        public EmployeeWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _loanService = new LoanService();

            MaxHeight = SystemParameters.WorkArea.Height;
            MaxWidth = SystemParameters.WorkArea.Width;
            UpdateMaximizeButtonContent();

            // Hiển thị tên
            txtEmployeeName.Text = "Xin chào, " + _currentUser.FullName;

            // Load dữ liệu lên ComboBox khi mở form
            LoadAllData();
        }

        private void LoadAllData()
        {
            // 1. Load cho Tab Lập Phiếu
            cmbBooks.ItemsSource = (System.Collections.IEnumerable)_loanService.GetAvailableBooks();
            cmbBooks.DisplayMemberPath = "Title";
            cmbBooks.SelectedValuePath = "BookId";
            dpBorrowDate.SelectedDate = DateTime.Now;
            dpDueDate.SelectedDate = DateTime.Now.AddDays(7);

            // 2. Load cho Tab Kho Sách (DataGrid Sách)
            // Nếu bạn muốn hiển thị Thể loại, nhớ đảm bảo trong DAL GetAvailableBooks có Include(b => b.Category)
            dgAvailableBooks.ItemsSource = (System.Collections.IEnumerable)_loanService.GetAvailableBooks();
            
            
        }

        private void txtSearchCccd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string cccdKeyword = txtSearchCccd.Text.Trim();

            // Gọi BLL để lấy dữ liệu và gán thẳng vào DataGrid
            dgActiveLoans.ItemsSource = _loanService.SearchActiveLoansByCccd(cccdKeyword);
        }

        // Sự kiện click nút XÁC NHẬN CHO MƯỢN
        // Sự kiện click nút XÁC NHẬN CHO MƯỢN
        private void btnCreateLoan_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra xem nhân viên đã điền đủ các trường bắt buộc chưa (Thêm txtPhoneNumber)
            if (string.IsNullOrWhiteSpace(txtCCCD.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtBirthYear.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNumber.Text) || // Bắt buộc nhập sđt
                cmbBooks.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ các thông tin bắt buộc (*) và chọn Sách!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Kiểm tra năm sinh có phải là số không
            if (!int.TryParse(txtBirthYear.Text, out int birthYear))
            {
                MessageBox.Show("Năm sinh phải là một con số hợp lệ!", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Lấy dữ liệu từ giao diện
            string cccd = txtCCCD.Text.Trim();
            string fullName = txtCustomerName.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();

            // Nếu txtEmail rỗng thì gán null, ngược lại lấy giá trị
            string email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();

            int bookId = (int)cmbBooks.SelectedValue;
            DateTime borrowDate = dpBorrowDate.SelectedDate ?? DateTime.Now;
            DateTime dueDate = dpDueDate.SelectedDate ?? DateTime.Now.AddDays(7);

            // 4. Gọi Service tạo phiếu 
            // LƯU Ý: Bạn cần đảm bảo hàm CreateNewLoan trong LoanService đã được cập nhật để nhận thêm 2 tham số này!
            string result = _loanService.CreateNewLoan(cccd, fullName, birthYear, phoneNumber, email, bookId, _currentUser.UserId, borrowDate, dueDate);

            if (result == "Success")
            {
                MessageBox.Show("Lập phiếu mượn thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                // Xóa rỗng form để chuẩn bị nhập cho người tiếp theo
                txtCCCD.Clear();
                txtCustomerName.Clear();
                txtBirthYear.Clear();
                txtPhoneNumber.Clear(); // Xóa sđt
                txtEmail.Clear();       // Xóa email

                LoadAllData(); // Cập nhật lại số lượng sách trong ComboBox
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                ToggleMaximize();
                return;
            }

            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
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

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Các hàm sự kiện rỗng để tránh lỗi Build
        //private void btnCreateLoan_Click(object sender, RoutedEventArgs e) { }

        private void txtSearchBook_TextChanged(object sender, TextChangedEventArgs e) 
        {
            string keyword = txtSearchBook.Text;
            var searchResult = _loanService.SearchBooks(keyword);

            // Cập nhật lại danh sách hiển thị trên DataGrid ngay lập tức
            dgAvailableBooks.ItemsSource = searchResult;
        }

        private void dgActiveLoans_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void btnReturnBook_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra xem nhân viên đã click chọn phiếu mượn nào trên DataGrid chưa
            if (dgActiveLoans.SelectedItem is Loan selectedLoan)
            {
                // Hiển thị hộp thoại xác nhận cho chắc chắn
                var confirm = MessageBox.Show($"Xác nhận độc giả {selectedLoan.Customer?.FullName} trả sách '{selectedLoan.Book?.Title}'?",
                                              "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (confirm == MessageBoxResult.Yes)
                {
                    // 2. Gọi BLL xử lý trả sách
                    string result = _loanService.ReturnBook(selectedLoan.LoanId);

                    if (result == "Success")
                    {
                        MessageBox.Show("Trả sách thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAllData(); // Refresh lại toàn bộ dữ liệu (cập nhật số lượng sách & ẩn phiếu đã trả)
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn từ danh sách trước khi nhấn Trả sách!", "Lưu ý", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void txtCCCD_LostFocus(object sender, RoutedEventArgs e)
        {
            string cccd = txtCCCD.Text.Trim();

            // Nếu ô CCCD trống thì không làm gì cả
            if (string.IsNullOrWhiteSpace(cccd))
                return;

            // Gọi Service để tìm khách hàng
            var customer = _loanService.GetCustomerByCccd(cccd);

            if (customer != null)
            {
                // Nếu đã tồn tại -> Tự động điền thông tin lên Form
                txtCustomerName.Text = customer.FullName;
                txtBirthYear.Text = customer.BirthYear.ToString();
                txtPhoneNumber.Text = customer.PhoneNumber;
                txtEmail.Text = customer.Email;
            }
            else
            {
                // Nếu là khách mới -> Xóa trắng các ô để nhập từ đầu (tránh sót dữ liệu của người trước)
                txtCustomerName.Clear();
                txtBirthYear.Clear();
                txtPhoneNumber.Clear();
                txtEmail.Clear();
            }
        }
    }
}