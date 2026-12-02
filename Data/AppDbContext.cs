using Microsoft.EntityFrameworkCore;
using BookStoreMVP.Models;
using System.Security.Cryptography;
using System.Text;

namespace BookStoreMVP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static void SeedData(AppDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.Categories.Any())
            {
                var c1 = new Category { Name = "Công nghệ thông tin", Description = "Sách lập trình, kiến trúc phần mềm" };
                var c2 = new Category { Name = "Văn học", Description = "Tiểu thuyết, truyện ngắn trong và ngoài nước" };
                var c3 = new Category { Name = "Kinh tế - Quản trị", Description = "Sách kinh doanh, tài chính cá nhân" };
                var c4 = new Category { Name = "Kỹ năng sống", Description = "Phát triển bản thân, tư duy" };
                db.Categories.AddRange(c1, c2, c3, c4);
                db.SaveChanges();

                db.Books.AddRange(
                    new Book
                    {
                        Title = "Clean Code - Mã Sạch",
                        Author = "Robert C. Martin",
                        Price = 245000,
                        StockQuantity = 15,
                        Description = "Cuốn sách gối đầu giường của lập trình viên về cách viết mã nguồn rõ ràng, dễ bảo trì.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c1.Id
                    },
                    new Book
                    {
                        Title = "Thiết Kế Hệ Thống Phân Tán",
                        Author = "Martin Kleppmann",
                        Price = 320000,
                        StockQuantity = 10,
                        Description = "Phân tích chuyên sâu về kiến trúc dữ liệu, khả năng mở rộng của các hệ thống lớn.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c1.Id
                    },
                    new Book
                    {
                        Title = "Nhà Giả Kim",
                        Author = "Paulo Coelho",
                        Price = 79000,
                        StockQuantity = 25,
                        Description = "Hành trình theo đuổi vận mệnh và lắng nghe trái tim của chàng chăn cừu Santiago.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c2.Id
                    },
                    new Book
                    {
                        Title = "Tuổi Trẻ Đáng Giá Bao Nhiêu",
                        Author = "Rosie Nguyễn",
                        Price = 85000,
                        StockQuantity = 20,
                        Description = "Những chia sẻ thực tế về việc học hỏi, trải nghiệm và định hướng bản thân cho người trẻ.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1495446815901-a7297e633e8d?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c4.Id
                    },
                    new Book
                    {
                        Title = "Tâm Lý Học Về Tiền",
                        Author = "Morgan Housel",
                        Price = 145000,
                        StockQuantity = 12,
                        Description = "Những bài học vượt thời gian về tiền bạc, lòng tham và hạnh phúc trong quản lý tài chính.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1589829085413-56de8ae18c73?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c3.Id
                    },
                    new Book
                    {
                        Title = "Đắc Nhân Tâm",
                        Author = "Dale Carnegie",
                        Price = 86000,
                        StockQuantity = 30,
                        Description = "Nghệ thuật thu phục lòng người và ứng xử khéo léo trong cuộc sống lẫn công việc.",
                        CoverImageUrl = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?auto=format&fit=crop&w=400&q=80",
                        CategoryId = c4.Id
                    }
                );
                db.SaveChanges();
            }

            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User
                    {
                        FullName = "Quản Trị Viên",
                        Email = "admin@bookstore.vn",
                        PasswordHash = HashPassword("admin123"),
                        Phone = "0901234567",
                        Address = "Kho tổng BookStore",
                        Role = "ADMIN"
                    },
                    new User
                    {
                        FullName = "Nguyễn Văn An",
                        Email = "khach@bookstore.vn",
                        PasswordHash = HashPassword("123456"),
                        Phone = "0987654321",
                        Address = "12 Nguyễn Huệ, TP. Quy Nhơn",
                        Role = "CUSTOMER"
                    }
                );
                db.SaveChanges();
            }
        }
    }
}
