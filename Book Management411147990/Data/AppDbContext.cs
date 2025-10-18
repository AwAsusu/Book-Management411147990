using Microsoft.EntityFrameworkCore;
using Book_Management411147990.Models; // ← 這要對應你 Models 資料夾裡的命名空間

namespace Book_Management411147990.Data
{
    public class AppDbContext : DbContext
    {
        // 建構子：用來接收連線設定（在 Program.cs 會設定）
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // 定義資料表（DbSet 代表一張表）
        public DbSet<Book> Books { get; set; }
    }
}

