using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NguyenNgoKhanhDuy_DH52200571.Data;

// Dùng cho lệnh Add-Migration / Update-Database
public class BongRoContextFactory : IDesignTimeDbContextFactory<BongRoContext>
{
    public BongRoContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var chuoiKetNoi = config.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=TrungTamBongRo;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<BongRoContext>().UseSqlServer(chuoiKetNoi).Options;
        return new BongRoContext(options);
    }
}
