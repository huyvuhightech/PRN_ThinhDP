using BookManagerLibrary.Entities;
using BookManagerLibrary.DAL;
using System;

namespace BookManagerLibrary.BLL
{
    public class LoanService
    {
        private LoanDal _loanDal = new LoanDal();

        // 1. Hàm tìm kiếm sách (phục vụ cho thanh tìm kiếm Live Search)
        public List<Book> SearchBooks(string keyword)
        {
            // Lấy tất cả sách có sẵn từ DAL
            var allAvailable = (List<Book>)_loanDal.GetAvailableBooks();

            if (string.IsNullOrWhiteSpace(keyword))
                return allAvailable;

            keyword = keyword.ToLower();

            // Lọc sách theo Tên hoặc Tác giả
            return allAvailable
                .Where(b => b.Title.ToLower().Contains(keyword) ||
                            b.Author.ToLower().Contains(keyword))
                .ToList();
        }

        // 2. Lấy danh sách phiếu mượn đang kích hoạt
        public List<Loan> GetActiveLoans()
        {
            return _loanDal.GetActiveLoans();
        }

        // 3. Nghiệp vụ Trả sách
        public string ReturnBook(int loanId)
        {
            try
            {
                var loan = _loanDal.GetLoanById(loanId);
                if (loan == null) return "Không tìm thấy phiếu mượn này!";

                var book = _loanDal.GetBookById(loan.BookId.Value);
                if (book == null) return "Không tìm thấy thông tin sách!";

                // Gọi DAL cập nhật trạng thái
                _loanDal.UpdateLoanAndBookForReturn(loan, book);

                // Lưu xuống Database
                _loanDal.SaveChanges();

                return "Success";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + (ex.InnerException?.Message ?? ex.Message);
            }
        }

        public object GetAvailableBooks() => _loanDal.GetAvailableBooks();

        // Thêm hàm này vào dưới hàm GetAvailableBooks()
        public Customer? GetCustomerByCccd(string cccd)
        {
            return _loanDal.GetCustomerByCccd(cccd);
        }
        public string CreateNewLoan(string cccd, string fullName, int birthYear, string phoneNumber, string? email, int bookId, int employeeId, DateTime borrowDate, DateTime dueDate)
        {
            // 1. Kiểm tra logic nghiệp vụ
            if (dueDate <= borrowDate)
                return "Lỗi: Ngày hạn trả phải sau ngày mượn!";

            var book = _loanDal.GetBookById(bookId);
            if (book == null || book.AvailableCopies <= 0)
                return "Lỗi: Sách này hiện đã hết trong kho!";

            try
            {
                // 2. Xử lý thông tin Khách hàng
                var customer = _loanDal.GetCustomerByCccd(cccd);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        Cccd = cccd,
                        FullName = fullName,
                        BirthYear = birthYear,
                        PhoneNumber = phoneNumber,
                        Email = email
                    };
                    _loanDal.AddCustomer(customer);
                }
                else
                {
                    // Cập nhật SĐT/Email nếu có thay đổi
                    if (!string.IsNullOrWhiteSpace(phoneNumber) && customer.PhoneNumber != phoneNumber)
                        customer.PhoneNumber = phoneNumber;

                    if (!string.IsNullOrWhiteSpace(email) && customer.Email != email)
                        customer.Email = email;
                }

                // 3. Khởi tạo Phiếu mượn
                Loan newLoan = new Loan
                {
                    BookId = bookId,
                    Customer = customer, // Gán object để EF tự động lấy ID
                    EmployeeId = employeeId,
                    BorrowDate = borrowDate,
                    DueDate = dueDate,
                    Status = "Đang mượn"
                };

                // 4. Gọi DAL để thêm phiếu mượn và trừ sách
                _loanDal.AddLoan(newLoan, book);

                // 5. Lưu toàn bộ (Khách hàng mới + Phiếu mượn + Cập nhật sách) cùng 1 lúc
                _loanDal.SaveChanges();

                return "Success";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + (ex.InnerException?.Message ?? ex.Message);
            }
        }
        // Hàm tìm kiếm mượn sách bằng CCCD
        public List<Loan> SearchActiveLoansByCccd(string cccd)
        {
            // Nếu ô nhập liệu trống, không show gì cả (trả về list rỗng)
            if (string.IsNullOrWhiteSpace(cccd))
            {
                return new List<Loan>();
            }

            // Nếu có nhập số, gọi xuống DAL để tìm kiếm
            return _loanDal.SearchActiveLoansByCccd(cccd);
        }
    }
}