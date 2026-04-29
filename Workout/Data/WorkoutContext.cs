using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Workout.Model;

namespace Workout.Data
{
    public class WorkoutContext : DbContext
    {
        public WorkoutContext (DbContextOptions<WorkoutContext> options)
            : base(options)
        {
        }

        public DbSet<Workout.Model.User> User { get; set; } = default!;
        public DbSet<Workout.Model.WorkoutLog> WorkoutLog { get; set; } = default!;
        public DbSet<Workout.Model.Exercise> Exercise { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Seed data for user table
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Wabby Bobby", Email = "wabby.bobby@example.com"},
                new User { Id = 2, Name = "Sally Sue", Email = "sally.sue@example.com"},
                new User { Id = 3, Name = "Tommy Tom", Email = "tommy.tom@example.com"}
                );
            modelBuilder.Entity<Exercise>().HasData(
                new Exercise { Id = 1, Name = "Push-up", Type = Workout.Model.Type.Strength, MuscleGroup = "Chest", Reps = 10, Sets = 3},
                new Exercise { Id = 2, Name = "Squat", Type = Workout.Model.Type.Strength, MuscleGroup = "Legs", Reps = 15, Sets = 3},
                new Exercise { Id = 3, Name = "Plank", Type = Workout.Model.Type.Strength, MuscleGroup = "Core", Duration = 60 },
                new Exercise { Id = 4, Name = "Running", Type = Workout.Model.Type.Cardio, MuscleGroup = "Legs",Duration = 30 }
                );
            //Seed data for workout log table
            modelBuilder.Entity<WorkoutLog>().HasData(
                new WorkoutLog { Id = 1, Date=DateTime.Today, UserId = 1, ExerciseId = 1}, //wabby bobby did push-ups
                new WorkoutLog { Id = 2, Date=DateTime.Today, UserId = 2, ExerciseId = 2}, //sally sue did squats
                new WorkoutLog { Id = 3, Date=DateTime.Today, UserId = 3, ExerciseId = 3} //tommy tom did planks

                );
        }
    }
}
