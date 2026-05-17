using Microsoft.EntityFrameworkCore;

namespace MvcBasic.Models
{
    public class MvcBasicContext : DbContext
    {
        public MvcBasicContext(DbContextOptions<MvcBasicContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members => Set<Member>();
    }
}
