using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GAM106_lab5 // Đảm bảo namespace trùng với tên project của bạn
{
    // Kế thừa từ IdentityDbContext để có sẵn các bảng User/Role
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}