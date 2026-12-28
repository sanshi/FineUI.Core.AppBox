using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace FineUI.Core.AppBox
{
    public class AppBoxContext : DbContext
    {
        public AppBoxContext(DbContextOptions<AppBoxContext> options) : base(options)
        {
        }

        public DbSet<Config> Configs { get; set; }
        public DbSet<Dept> Depts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Title> Titles { get; set; }
        public DbSet<Online> Onlines { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Power> Powers { get; set; }
        public DbSet<Menu> Menus { get; set; }

        // 在事务内锁定已有的用户行，让同一用户的登录请求依次登记在线状态。
        internal async Task LockUserAsync(int userID)
        {
            await Database.SqlQuery<int>(
                $"SELECT ID AS [Value] FROM dbo.Users WITH (UPDLOCK) WHERE ID = {userID}").SingleAsync();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // https://docs.microsoft.com/en-us/ef/core/modeling/relationships
            // 多对多：不支持没有实体类来表示联接表的多对多关系。
            //modelBuilder.Entity<RoleUser>()
            //    .ToTable("RoleUsers")
            //    .HasKey(t => new { t.RoleID, t.UserID });
            //modelBuilder.Entity<RoleUser>()
            //    .HasOne(u => u.User)
            //    .WithMany(u => u.RoleUsers)
            //    .HasForeignKey(u => u.UserID);
            //modelBuilder.Entity<RoleUser>()
            //   .HasOne(u => u.Role)
            //   .WithMany(u => u.RoleUsers)
            //   .HasForeignKey(u => u.RoleID);

            //modelBuilder.Entity<TitleUser>()
            //    .ToTable("TitleUsers")
            //    .HasKey(t => new { t.TitleID, t.UserID });
            //modelBuilder.Entity<TitleUser>()
            //    .HasOne(u => u.User)
            //    .WithMany(u => u.TitleUsers)
            //    .HasForeignKey(u => u.UserID);
            //modelBuilder.Entity<TitleUser>()
            //   .HasOne(u => u.Title)
            //   .WithMany(u => u.TitleUsers)
            //   .HasForeignKey(u => u.TitleID);

            //modelBuilder.Entity<RolePower>()
            //    .ToTable("RolePowers")
            //    .HasKey(t => new { t.RoleID, t.PowerID });
            //modelBuilder.Entity<RolePower>()
            //    .HasOne(u => u.Role)
            //    .WithMany(u => u.RolePowers)
            //    .HasForeignKey(u => u.RoleID);
            //modelBuilder.Entity<RolePower>()
            //   .HasOne(u => u.Power)
            //   .WithMany(u => u.RolePowers)
            //   .HasForeignKey(u => u.PowerID);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.Users)
                .WithMany(u => u.Roles)
                .UsingEntity("RoleUsers");


            modelBuilder.Entity<Title>()
                .HasMany(t => t.Users)
                .WithMany(u => u.Titles)
                .UsingEntity("TitleUsers");


            modelBuilder.Entity<Role>()
                .HasMany(r => r.Powers)
                .WithMany(p => p.Roles)
                .UsingEntity("RolePowers");

            // 自包含
            modelBuilder.Entity<Dept>()
                .HasOne(d => d.Parent)
                .WithMany(d => d.Children)
                .HasForeignKey(d => d.ParentID)
                .IsRequired(false);

            modelBuilder.Entity<Menu>()
                .HasOne(m => m.Parent)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentID)
                .IsRequired(false);


            // 一对多
            modelBuilder.Entity<User>()
                .HasOne(u => u.Dept)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DeptID)
                .IsRequired(false);


            modelBuilder.Entity<Online>()
                .HasIndex(o => o.UserID)
                .IsUnique()
                .HasDatabaseName("UX_Onlines_UserID");

            // 单个导航属性
            modelBuilder.Entity<Online>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(d => d.UserID)
                .IsRequired();

            modelBuilder.Entity<Menu>()
                .HasOne(m => m.ViewPower)
                .WithMany()
                .HasForeignKey(m => m.ViewPowerID)
                .IsRequired(false);
        }


    }
}