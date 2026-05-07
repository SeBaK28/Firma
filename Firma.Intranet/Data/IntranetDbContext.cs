using Microsoft.EntityFrameworkCore;
using Firma.Intranet.Models;

namespace Firma.Intranet.Data
{
    public class IntranetDbContext : DbContext
    {
        public IntranetDbContext(DbContextOptions<IntranetDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<MaintenanceTicket> MaintenanceTickets { get; set; }
        public DbSet<HousekeepingTask> HousekeepingTasks { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<ShiftSchedule> ShiftSchedules { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<InternalAnnouncement> InternalAnnouncements { get; set; }
        public DbSet<DailyFinancialReport> DailyFinancialReports { get; set; }
    }
}