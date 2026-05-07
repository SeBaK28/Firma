using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Firma.PortalWWW.Models;
using Microsoft.EntityFrameworkCore;

namespace Firma.PortalWWW.Data
{
    public class PortalDbContext : DbContext
    {
        public PortalDbContext(DbContextOptions<PortalDbContext> options) : base(options) { }

        public DbSet<GuestProfile> GuestProfiles { get; set; }
        public DbSet<RoomCategory> RoomCategories { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<ExtraService> ExtraServices { get; set; }
        public DbSet<GuestReview> GuestReviews { get; set; }
        public DbSet<PromotionPackage> PromotionPackages { get; set; }
        public DbSet<ContactInquiry> ContactInquiries { get; set; }
    }
}