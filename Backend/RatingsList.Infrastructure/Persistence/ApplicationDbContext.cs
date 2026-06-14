using Microsoft.EntityFrameworkCore;
using RatingsList.Domain.Entities;
using RatingsList.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets represent tables in our database
        public DbSet<User> Users { get; set; }
        public DbSet<MediaItem> MediaItems { get; set; }
        public DbSet<UserMediaActivity> UserMediaActivities { get; set; }
        public DbSet<UserFollower> UserFollowers { get; set; }
        public DbSet<ActivityFeed> ActivityFeeds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the self-referencing many-to-many relationship for followers
            // Using Restrict to prevent multiple cascade paths in SQL 
            modelBuilder.Entity<UserFollower>()
                .HasOne(uf => uf.Follower)
                .WithMany(u => u.Following)
                .HasForeignKey(uf => uf.FollowerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserFollower>()
                .HasOne(uf => uf.Followed)
                .WithMany(u => u.Followers)
                .HasForeignKey(uf => uf.FollowedId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure UserMediaActivity relationship to prevent cascade loops
            modelBuilder.Entity<UserMediaActivity>()
                .HasOne(uma => uma.User)
                .WithMany(u => u.Activities)
                .HasForeignKey(uma => uma.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserMediaActivity>()
                .HasOne(uma => uma.MediaItem)
                .WithMany(mi => mi.UserActivities)
                .HasForeignKey(uma => uma.MediaItemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
