using Microsoft.EntityFrameworkCore;

namespace WMS.DAL.DataAccess.EF
{
    public class WarehouseContext : DbContext
    {
        
        public WarehouseContext(DbContextOptions<WarehouseContext> options) : base(options)
        {
        }
    }
}