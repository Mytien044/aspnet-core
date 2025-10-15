using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace MyProject01.EntityFrameworkCore
{
    public static class MyProject01DbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<MyProject01DbContext> builder, string connectionString)
        {
            // ⚙️ Cấu hình kết nối SQL Server — KHÔNG dùng retry để tránh lỗi transaction (Seed lỗi)
            builder.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    // ❌ Bỏ EnableRetryOnFailure để tránh xung đột với UnitOfWork/Transaction trong ABP
                    // Nếu cần, có thể bật lại sau khi seed thành công
                });
        }

        public static void Configure(DbContextOptionsBuilder<MyProject01DbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(
                connection,
                sqlOptions =>
                {
                    // ❌ Bỏ EnableRetryOnFailure ở đây luôn
                });
        }
    }
}
