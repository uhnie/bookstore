using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreMVP.Data;
using BookStoreMVP.Models;

namespace BookStoreMVP.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AuthController(AppDbContext db) => _db = db;

        public record RegisterDto(string FullName, string Email, string Password, string? Phone, string? Address);
        public record LoginDto(string Email, string Password);

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ họ tên, email và mật khẩu." });

            if (_db.Users.Any(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email đã được sử dụng." });

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = AppDbContext.HashPassword(dto.Password),
                Phone = dto.Phone ?? "",
                Address = dto.Address ?? "",
                Role = "CUSTOMER"
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok(new { message = "Đăng ký thành công!" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var hash = AppDbContext.HashPassword(dto.Password);
            var user = _db.Users.FirstOrDefault(u => u.Email == dto.Email && u.PasswordHash == hash);
            if (user == null)
                return Unauthorized(new { message = "Sai email hoặc mật khẩu." });

            return Ok(new
            {
                user = new
                {
                    id = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    phone = user.Phone,
                    address = user.Address,
                    role = user.Role
                }
            });
        }
    }

    [ApiController]
    [Route("api")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) => _db = db;

        [HttpGet("categories")]
        public IActionResult GetCategories() => Ok(_db.Categories.ToList());

        [HttpGet("books")]
        public IActionResult GetBooks([FromQuery] int? categoryId, [FromQuery] string? search)
        {
            var query = _db.Books.Include(b => b.Category).Where(b => b.IsActive).AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(kw) || b.Author.ToLower().Contains(kw));
            }

            var result = query.OrderByDescending(b => b.Id).Select(b => new
            {
                b.Id,
                b.Title,
                b.Author,
                b.Price,
                b.StockQuantity,
                b.Description,
                b.CoverImageUrl,
                b.CategoryId,
                CategoryName = b.Category != null ? b.Category.Name : ""
            }).ToList();

            return Ok(result);
        }

        [HttpPost("books")]
        public IActionResult CreateBook([FromBody] Book book)
        {
            if (string.IsNullOrWhiteSpace(book.CoverImageUrl))
                book.CoverImageUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&w=400&q=80";

            book.IsActive = true;
            _db.Books.Add(book);
            _db.SaveChanges();
            return Ok(new { message = "Thêm sách thành công!", id = book.Id });
        }

        [HttpPut("books/{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book input)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound(new { message = "Không tìm thấy sách." });

            book.Title = input.Title;
            book.Author = input.Author;
            book.Price = input.Price;
            book.StockQuantity = input.StockQuantity;
            book.CategoryId = input.CategoryId;
            book.Description = input.Description;
            if (!string.IsNullOrWhiteSpace(input.CoverImageUrl))
                book.CoverImageUrl = input.CoverImageUrl;

            _db.SaveChanges();
            return Ok(new { message = "Cập nhật sách thành công!" });
        }

        [HttpDelete("books/{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound();
            book.IsActive = false;
            _db.SaveChanges();
            return Ok(new { message = "Đã xóa sách khỏi danh mục." });
        }
    }

    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        public record CartItemDto(int BookId, int Quantity);
        public record CreateOrderDto(int UserId, string ReceiverName, string ReceiverPhone, string ShippingAddress, List<CartItemDto> Items);
        public record StatusDto(string Status);

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống." });

            if (string.IsNullOrWhiteSpace(dto.ReceiverName) || string.IsNullOrWhiteSpace(dto.ReceiverPhone) || string.IsNullOrWhiteSpace(dto.ShippingAddress))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ thông tin nhận hàng." });

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in dto.Items)
            {
                var book = _db.Books.Find(item.BookId);
                if (book == null)
                    return BadRequest(new { message = $"Sách ID {item.BookId} không tồn tại." });
                if (book.StockQuantity < item.Quantity)
                    return BadRequest(new { message = $"Sách '{book.Title}' chỉ còn {book.StockQuantity} cuốn trong kho." });

                totalAmount += book.Price * item.Quantity;
                book.StockQuantity -= item.Quantity;

                orderItems.Add(new OrderItem
                {
                    BookId = book.Id,
                    Quantity = item.Quantity,
                    UnitPrice = book.Price
                });
            }

            var order = new Order
            {
                UserId = dto.UserId,
                ReceiverName = dto.ReceiverName,
                ReceiverPhone = dto.ReceiverPhone,
                ShippingAddress = dto.ShippingAddress,
                TotalAmount = totalAmount,
                Status = "PENDING",
                OrderItems = orderItems
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            return Ok(new { message = "Đặt hàng thành công!", orderId = order.Id });
        }

        [HttpGet("my-orders/{userId}")]
        public IActionResult GetMyOrders(int userId)
        {
            var orders = _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.ReceiverName,
                    o.ReceiverPhone,
                    o.ShippingAddress,
                    o.TotalAmount,
                    o.Status,
                    o.OrderDate,
                    Items = o.OrderItems.Select(i => new
                    {
                        Title = i.Book != null ? i.Book.Title : "",
                        i.Quantity,
                        i.UnitPrice
                    })
                }).ToList();

            return Ok(orders);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    UserEmail = o.User != null ? o.User.Email : "",
                    o.ReceiverName,
                    o.ReceiverPhone,
                    o.ShippingAddress,
                    o.TotalAmount,
                    o.Status,
                    o.OrderDate,
                    Items = o.OrderItems.Select(i => new
                    {
                        Title = i.Book != null ? i.Book.Title : "",
                        i.Quantity,
                        i.UnitPrice
                    })
                }).ToList();

            return Ok(orders);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] StatusDto dto)
        {
            var order = _db.Orders.Find(id);
            if (order == null) return NotFound();
            order.Status = dto.Status;
            _db.SaveChanges();
            return Ok(new { message = "Đã cập nhật trạng thái đơn hàng." });
        }
    }
}
