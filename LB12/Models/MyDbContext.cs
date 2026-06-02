using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LB12.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BillingPeriod> BillingPeriods { get; set; }

    public virtual DbSet<BillingSlip> BillingSlips { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Rate> Rates { get; set; }

    public virtual DbSet<StatusDocument> StatusDocuments { get; set; }

    public virtual DbSet<TrackingCard> TrackingCards { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=ADCLG1;Database=Zarplata_TRPO;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.IdAudit).HasName("PK__AUDIT_LO__1614D253FD173529");

            entity.ToTable("AUDIT_LOG");

            entity.Property(e => e.IdAudit).HasColumnName("ID_audit");
            entity.Property(e => e.Action).HasMaxLength(20);
            entity.Property(e => e.DateTime)
                .HasPrecision(0)
                .HasColumnName("Date_time");
            entity.Property(e => e.IdEmployee).HasColumnName("ID_employee");
            entity.Property(e => e.TableName)
                .HasMaxLength(20)
                .HasColumnName("Table_name");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.IdEmployee)
                .HasConstraintName("FK_AUDIT_EMP");
        });

        modelBuilder.Entity<BillingPeriod>(entity =>
        {
            entity.HasKey(e => e.IdPeriod).HasName("PK__BILLING___EE5EC9608647B300");

            entity.ToTable("BILLING_PERIODS");

            entity.Property(e => e.IdPeriod).HasColumnName("ID_period");
            entity.Property(e => e.PeriodEnd).HasColumnName("Period_end");
            entity.Property(e => e.PeriodStart).HasColumnName("Period_start");
            entity.Property(e => e.PeriodType)
                .HasMaxLength(20)
                .HasColumnName("Period_type");
        });

        modelBuilder.Entity<BillingSlip>(entity =>
        {
            entity.HasKey(e => e.NumberBillingSlip).HasName("PK__BILLING___8233B5DF35DDA239");

            entity.ToTable("BILLING_SLIP");

            entity.Property(e => e.NumberBillingSlip).HasColumnName("Number_billing_slip");
            entity.Property(e => e.BasicPayment)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("Basic_payment");
            entity.Property(e => e.BillingDate).HasColumnName("Billing_date");
            entity.Property(e => e.Commissions).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.IdEmployee).HasColumnName("ID_employee");
            entity.Property(e => e.IdPeriod).HasColumnName("ID_period");
            entity.Property(e => e.IdStatusDocument).HasColumnName("ID_status_document");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.BillingSlips)
                .HasForeignKey(d => d.IdEmployee)
                .HasConstraintName("FK_SLIP_EMP");

            entity.HasOne(d => d.IdPeriodNavigation).WithMany(p => p.BillingSlips)
                .HasForeignKey(d => d.IdPeriod)
                .HasConstraintName("FK_SLIP_PERIOD");

            entity.HasOne(d => d.IdStatusDocumentNavigation).WithMany(p => p.BillingSlips)
                .HasForeignKey(d => d.IdStatusDocument)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_SLIP_STATUS");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.IdEmployee).HasName("PK__EMPLOYEE__D9846634BB72509A");

            entity.ToTable("EMPLOYEE");

            entity.Property(e => e.IdEmployee).HasColumnName("ID_employee");
            entity.Property(e => e.DateAdd).HasColumnName("Date_add");
            entity.Property(e => e.IdPaymentMeth).HasColumnName("ID_payment_meth");
            entity.Property(e => e.IdPost).HasColumnName("ID_post");
            entity.Property(e => e.IdRate).HasColumnName("ID_rate");
            entity.Property(e => e.Login).HasMaxLength(20);
            entity.Property(e => e.NameEmp)
                .HasMaxLength(50)
                .HasColumnName("Name_emp");
            entity.Property(e => e.Password).HasMaxLength(20);

            entity.HasOne(d => d.IdPaymentMethNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdPaymentMeth)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_EMP_PAYMENT_M");

            entity.HasOne(d => d.IdPostNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdPost)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_EMP_POST");

            entity.HasOne(d => d.IdRateNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdRate)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_EMP_RATE");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrders).HasName("PK__ORDERS__D16B9390BB676B9F");

            entity.ToTable("ORDERS");

            entity.Property(e => e.IdOrders).HasColumnName("ID_orders");
            entity.Property(e => e.AmountSales).HasColumnName("Amount_sales");
            entity.Property(e => e.IdStatusDocument).HasColumnName("ID_status_document");
            entity.Property(e => e.OrderDate).HasColumnName("Order_date");

            entity.HasOne(d => d.IdStatusDocumentNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdStatusDocument)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ORDERS_STATUS");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.IdPaymentMethod).HasName("PK__PAYMENT___58E379BDCEDF8D8B");

            entity.ToTable("PAYMENT_METHOD");

            entity.Property(e => e.IdPaymentMethod).HasColumnName("ID_payment_method");
            entity.Property(e => e.NameMethod)
                .HasMaxLength(20)
                .HasColumnName("Name_method");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.IdPost).HasName("PK__POST__961C90DF3854CF21");

            entity.ToTable("POST");

            entity.Property(e => e.IdPost).HasColumnName("ID_post");
            entity.Property(e => e.LevelAccess).HasColumnName("Level_access");
            entity.Property(e => e.NamePost)
                .HasMaxLength(20)
                .HasColumnName("Name_post");
        });

        modelBuilder.Entity<Rate>(entity =>
        {
            entity.HasKey(e => e.IdRate).HasName("PK__RATE__719EA6A6C86C54C5");

            entity.ToTable("RATE");

            entity.Property(e => e.IdRate).HasColumnName("ID_rate");
            entity.Property(e => e.PercentSize)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("Percent_size");
            entity.Property(e => e.RateSize).HasColumnName("Rate_size");
            entity.Property(e => e.RateType)
                .HasMaxLength(20)
                .HasColumnName("Rate_type");
        });

        modelBuilder.Entity<StatusDocument>(entity =>
        {
            entity.HasKey(e => e.IdStatusDocument).HasName("PK__STATUS_D__6B4649F658F9CCBB");

            entity.ToTable("STATUS_DOCUMENT");

            entity.Property(e => e.IdStatusDocument).HasColumnName("ID_status_document");
            entity.Property(e => e.NameStatus)
                .HasMaxLength(20)
                .HasColumnName("Name_status");
        });

        modelBuilder.Entity<TrackingCard>(entity =>
        {
            entity.HasKey(e => e.IdTrackingCard).HasName("PK__TRACKING__701FB60EB21D3DB7");

            entity.ToTable("TRACKING_CARD");

            entity.Property(e => e.IdTrackingCard).HasColumnName("ID_tracking_card");
            entity.Property(e => e.IdEmployee).HasColumnName("ID_employee");
            entity.Property(e => e.IdStatusDocument).HasColumnName("ID_status_document");
            entity.Property(e => e.TimeEnd).HasColumnName("Time_end");
            entity.Property(e => e.TimeStart).HasColumnName("Time_start");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.TrackingCards)
                .HasForeignKey(d => d.IdEmployee)
                .HasConstraintName("FK_TRACKING_EMP");

            entity.HasOne(d => d.IdStatusDocumentNavigation).WithMany(p => p.TrackingCards)
                .HasForeignKey(d => d.IdStatusDocument)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TRACKING_STATUS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
