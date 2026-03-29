using BookManagerLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BookManagerLibrary.DAL
{
    public class LoanDal
    {
        private WpfLibraryDbContext _context;

        public LoanDal()
        {
            _context = new WpfLibraryDbContext();
        }

        // Lấy danh sách sách còn sẵn
        public List<Book> GetAvailableBooks()
        {
            return _context.Books.Where(b => b.AvailableCopies > 0).ToList();
        }

        // Lấy thông tin 1 quyển sách theo ID
        public Book? GetBookById(int bookId)
        {
            return _context.Books.FirstOrDefault(b => b.BookId == bookId);
        }

        // Lấy khách hàng theo CCCD
        public Customer? GetCustomerByCccd(string cccd)
        {
            return _context.Customers.FirstOrDefault(c => c.Cccd == cccd);
        }

        // Thêm khách hàng mới
        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        // Hàm lưu phiếu mượn (Giữ nguyên logic của bạn, chỉ bỏ SaveChanges để gọi sau)
        public void AddLoan(Loan newLoan, Book book)
        {
            _context.Loans.Add(newLoan);

            // Cập nhật lại số lượng sách (AvailableCopies)
            book.AvailableCopies -= 1;
        }

        // Hàm lưu toàn bộ thay đổi xuống Database
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // Thêm thư viện này ở đầu file LoanDal.cs
        // using Microsoft.EntityFrameworkCore;

        // 1. Lấy danh sách các phiếu mượn chưa trả (bao gồm cả thông tin Khách và Sách)
        public List<Loan> GetActiveLoans()
        {
            return _context.Loans
                .Include(l => l.Customer) // Join với bảng Customer để lấy FullName
                .Include(l => l.Book)     // Join với bảng Book để lấy Title
                .Where(l => l.Status != "Đã trả")
                .ToList();
        }

        // 2. Lấy 1 phiếu mượn theo ID
        public Loan? GetLoanById(int loanId)
        {
            return _context.Loans.FirstOrDefault(l => l.LoanId == loanId);
        }

        // 3. Hàm xử lý trả sách (DAL chỉ làm nhiệm vụ Update DB)
        public void UpdateLoanAndBookForReturn(Loan loan, Book book)
        {
            loan.Status = "Đã trả";
            loan.ReturnDate = DateTime.Now;

            // Trả sách thì kho được cộng thêm 1
            book.AvailableCopies += 1;
        }
        // Hàm tìm phiếu mượn theo CCCD (Chỉ lấy các phiếu chưa trả)
        public List<Loan> SearchActiveLoansByCccd(string cccdKeyword)
        {
            return _context.Loans
                .Include(l => l.Customer) // Load thông tin khách
                .Include(l => l.Book)     // Load thông tin sách
                .Where(l => l.Status != "Đã trả" && l.Customer.Cccd.Contains(cccdKeyword))
                .ToList();
        }
    }
}