using EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<SalaryPayment> SalaryPayments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // USER TABLE
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id");

                entity.Property(e => e.Username)
                    .HasColumnName("username");

                entity.Property(e => e.Email)
                    .HasColumnName("email");

                entity.Property(e => e.PasswordHash)
                    .HasColumnName("password_hash");

                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id");

                entity.Property(e => e.IsActive)
                    .HasColumnName("is_active");
            });

            // ATTENDANCE TABLE
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.ToTable("attendance");

                entity.Property(e => e.AttendanceId)
                    .HasColumnName("attendance_id");

                entity.Property(e => e.EmployeeId)
                    .HasColumnName("employee_id");

                entity.Property(e => e.AttendanceDate)
                    .HasColumnName("attendance_date");

                entity.Property(e => e.CheckInTime)
                    .HasColumnName("check_in_time");

                entity.Property(e => e.CheckOutTime)
                    .HasColumnName("check_out_time");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at");
            });

            // EMPLOYEES TABLE
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employees");

                entity.Property(e => e.EmployeeId)
                    .HasColumnName("employee_id");

                entity.Property(e => e.EmployeeCode)
                    .HasColumnName("employee_code");

                entity.Property(e => e.FirstName)
                    .HasColumnName("first_name");

                entity.Property(e => e.LastName)
                    .HasColumnName("last_name");

                entity.Property(e => e.DepartmentId)
                    .HasColumnName("department_id");

                entity.Property(e => e.ManagerId)
                    .HasColumnName("manager_id");

                entity.Property(e => e.HireDate)
                    .HasColumnName("hire_date");

                entity.Property(e => e.EmploymentType)
                    .HasColumnName("employment_type");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at");
            });

            // DEPARTMENTS
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("departments");

                entity.Property(e => e.DepartmentId)
                    .HasColumnName("department_id");

                entity.Property(e => e.DepartmentName)
                    .HasColumnName("department_name");
            });
            // LEAVE REQUESTS
            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.ToTable("leave_requests");

                entity.HasKey(e => e.LeaveId);

                entity.Property(e => e.LeaveId)
                    .HasColumnName("leave_id");

                entity.Property(e => e.EmployeeId)
                    .HasColumnName("employee_id");

                entity.Property(e => e.LeaveType)
                    .HasColumnName("leave_type");

                entity.Property(e => e.StartDate)
                    .HasColumnName("start_date");

                entity.Property(e => e.EndDate)
                    .HasColumnName("end_date");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at");
            });

            modelBuilder.Entity<SalaryPayment>(entity =>
            {
                entity.ToTable("salary_payments");

                entity.HasKey(e => e.PaymentId);

                entity.Property(e => e.PaymentId)
                    .HasColumnName("payment_id");

                entity.Property(e => e.EmployeeId)
                    .HasColumnName("employee_id");

                entity.Property(e => e.PaymentMonth)
                    .HasColumnName("payment_month");

                entity.Property(e => e.PaymentYear)
                    .HasColumnName("payment_year");

                entity.Property(e => e.BasicSalary)
                    .HasColumnName("basic_salary");

                entity.Property(e => e.Bonus)
                    .HasColumnName("bonus");

                entity.Property(e => e.Deductions)
                    .HasColumnName("deductions");

                entity.Property(e => e.NetSalary)
                    .HasColumnName("net_salary");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("payment_date");
            });



            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("audit_logs");

                entity.HasKey(e => e.LogId);

                entity.Property(e => e.LogId)
                    .HasColumnName("log_id");

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id");

                entity.Property(e => e.EntityName)
                    .HasColumnName("entity_name");

                entity.Property(e => e.EntityId)
                    .HasColumnName("entity_id");

                entity.Property(e => e.LogTime)
                    .HasColumnName("log_time");
            });
        }
    }
}
