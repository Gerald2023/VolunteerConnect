using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AgileTeam3.VolunteerConnect.PL;

public partial class VolunteerConnectEntities : DbContext
{
    public VolunteerConnectEntities()
    {
    }

    public VolunteerConnectEntities(DbContextOptions<VolunteerConnectEntities> options)
        : base(options)
    {
    }

    public virtual DbSet<tblJob_Listing> tblJob_Listings { get; set; }

    public virtual DbSet<tblJob_User> tblJob_Users { get; set; }

    public virtual DbSet<tblNonprofit_Business> tblNonprofit_Businesses { get; set; }

    public virtual DbSet<tblProessional_Affiliation> tblProessional_Affiliations { get; set; }

    public virtual DbSet<tblUser_Profile> tblUser_Profiles { get; set; }

    public virtual DbSet<tblUser_Type> tblUser_Types { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AgileTeam3.VolunteerConnect.DB;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<tblJob_Listing>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblJob_L__3214EC0776682170");

            entity.ToTable("tblJob_Listing");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<tblJob_User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblJob_U__3214EC07D6BF63FD");

            entity.ToTable("tblJob_User");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Job_listingId)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<tblNonprofit_Business>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblNonpr__3214EC07CD941ECA");

            entity.ToTable("tblNonprofit_Business");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ImagePath).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<tblProessional_Affiliation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblProes__3214EC07B5253B3A");

            entity.ToTable("tblProessional_Affiliation");

            entity.Property(e => e.Id).ValueGeneratedNever();
            //entity.Property(e => e.Position).HasColumnType("text");
        });

        modelBuilder.Entity<tblUser_Profile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUser___3214EC07FA73DEE0");

            entity.ToTable("tblUser_Profile");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.ImagePath).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(28);
        });

        modelBuilder.Entity<tblUser_Type>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUser___3214EC0733098393");

            entity.ToTable("tblUser_Type");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
