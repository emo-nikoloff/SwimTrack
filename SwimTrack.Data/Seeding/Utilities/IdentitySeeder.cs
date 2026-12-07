using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

using SwimTrack.Data.Models;
using SwimTrack.Shared.Enums;
using static SwimTrack.Shared.Constants.ApplicationDefaults.Identity.Role;
using static SwimTrack.Shared.Constants.ValidationMessages.Identity;

namespace SwimTrack.Data.Seeding.Utilities;

public static class IdentitySeeder
{
    public static readonly IReadOnlyCollection<string> DefaultRoles = new[] {
        User,
        Manager,
        Admin };

    public static void SeedRoles(IServiceProvider serviceProvider)
    {
        RoleManager<IdentityRole> roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();
        foreach (string roleName in DefaultRoles)
        {
            bool roleExists = roleManager.RoleExistsAsync(roleName)
                .GetAwaiter()
                .GetResult();
            if (roleExists)
            {
                continue;
            }

            IdentityRole identityRole = new IdentityRole(roleName);
            IdentityResult result = roleManager.CreateAsync(identityRole)
                .GetAwaiter()
                .GetResult();
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Format(
                    InvalidIdentityRoleOperation,
                    roleName
                ));
            }
        }
    }

    public static void SeedAdminUser(IServiceProvider serviceProvider, string adminEmail, string adminPassword)
    {
        UserManager<IdentityUser> userManager = serviceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        IdentityUser? adminUser = userManager.FindByEmailAsync(adminEmail)
            .GetAwaiter()
            .GetResult();
        if (adminUser != null)
        {
            return;
        }

        adminUser = new IdentityUser(adminEmail)
        {
            Email = adminEmail,
            EmailConfirmed = true,
        };

        IdentityResult result = userManager.CreateAsync(adminUser, adminPassword)
            .GetAwaiter()
            .GetResult();
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Format(
                InvalidAdminUserSeedOperation,
                adminEmail
            ));
        }

        result = userManager.AddToRoleAsync(adminUser, Admin)
            .GetAwaiter()
            .GetResult();
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Format(
                InvalidAdminUserRoleOperation,
                adminEmail,
                Admin
            ));
        }
    }

    public static void SeedUser(IServiceProvider serviceProvider, string userEmail, string userPassword)
    {
        UserManager<IdentityUser> userManager = serviceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        IdentityUser? user = userManager.FindByEmailAsync(userEmail)
            .GetAwaiter()
            .GetResult();
        if (user != null)
        {
            return;
        }

        user = new IdentityUser(userEmail)
        {
            Email = userEmail,
            EmailConfirmed = true,
        };

        IdentityResult result = userManager.CreateAsync(user, userPassword)
            .GetAwaiter()
            .GetResult();
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Format(
                InvalidUserSeedOperation,
                userEmail
            ));
        }

        result = userManager.AddToRoleAsync(user, User)
            .GetAwaiter()
            .GetResult();
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Format(
                InvalidUserRoleOperation,
                userEmail,
                User
            ));
        }

        SwimTrackDbContext dbContext = serviceProvider
            .GetRequiredService<SwimTrackDbContext>();

        SeedUserTrainingData(dbContext, user.Id);
    }

    private static void SeedUserTrainingData(SwimTrackDbContext dbContext, string userId)
    {
        DateTime today = DateTime.Today;

        SwimmingPool cityAquaticPool = new()
        {
            Name = "City Aquatic Center",
            Length = 25,
            Location = "Sofia, Center",
            UserId = userId,
        };

        SwimmingPool olympicPool = new()
        {
            Name = "Diana Olympic Pool",
            Length = 50,
            Location = "Sofia, Izgrev",
            UserId = userId,
        };

        SwimmingPool clubPool = new()
        {
            Name = "Spartak Indoor Pool",
            Length = 25,
            Location = "Sofia, Lozenets",
            UserId = userId,
        };

        TrainingGoal enduranceGoal = new()
        {
            Title = "Winter Aerobic Base 50 km",
            TargetDistance = 50_000,
            StartDate = today.AddDays(-45),
            EndDate = today.AddDays(45),
            UserId = userId,
        };

        TrainingGoal thresholdGoal = new()
        {
            Title = "1500m Threshold Prep",
            TargetDistance = 25_000,
            StartDate = today.AddDays(-10),
            EndDate = today.AddDays(60),
            UserId = userId,
        };

        IReadOnlyCollection<TrainingPlan> trainingPlans = new List<TrainingPlan>
        {
            new TrainingPlan
            {
                Title = "Aerobic Base Block",
                TrainingGoal = enduranceGoal,
                SwimmingPool = cityAquaticPool,
                StartDate = today.AddDays(-6),
                EndDate = today.AddDays(8),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(-5),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Notes = "Steady freestyle warm-up and 4x300m pull buoy.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 2000,
                            ActualDuration = 44,
                            CompletedOn = today.AddDays(-5),
                            Notes = "Smooth stroke rhythm throughout all sets.",
                            SwimmingPool = cityAquaticPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(-3),
                        PlannedDistance = 2200,
                        PlannedDuration = 50,
                        Notes = "6x200m aerobic threshold with 20s rest.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 2300,
                            ActualDuration = 51,
                            CompletedOn = today.AddDays(-3),
                            Notes = "Added an extra 100m cool-down.",
                            SwimmingPool = cityAquaticPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(-1),
                        PlannedDistance = 1800,
                        PlannedDuration = 40,
                        Notes = "Easy recovery swim with bilateral breathing.",
                        Status = WorkoutStatus.Skipped,
                    },
                    new Workout
                    {
                        Date = today,
                        PlannedDistance = 2400,
                        PlannedDuration = 55,
                        Notes = "Main set: 6x300m steady aerobic pace, 20s rest.",
                        Status = WorkoutStatus.Planned,
                    },
                    new Workout
                    {
                        Date = today.AddDays(2),
                        PlannedDistance = 2500,
                        PlannedDuration = 55,
                        Notes = "Descending 500m repeats with snorkel.",
                        Status = WorkoutStatus.Planned,
                    },
                    new Workout
                    {
                        Date = today.AddDays(5),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Notes = "Endurance check and easy kick cool-down.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Threshold & Speed",
                TrainingGoal = thresholdGoal,
                SwimmingPool = olympicPool,
                StartDate = today.AddDays(-2),
                EndDate = today.AddDays(12),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(-2),
                        PlannedDistance = 1500,
                        PlannedDuration = 35,
                        Notes = "10x100m on 1:50 send-off.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 1500,
                            ActualDuration = 33,
                            CompletedOn = today.AddDays(-2),
                            Notes = "Held consistent 1:35/100m pace.",
                            SwimmingPool = olympicPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(1),
                        PlannedDistance = 1800,
                        PlannedDuration = 40,
                        Notes = "8x150m negative split intervals.",
                        Status = WorkoutStatus.Planned,
                    },
                    new Workout
                    {
                        Date = today.AddDays(4),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Notes = "4x400m race pace simulation.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Technique & Drills",
                SwimmingPool = clubPool,
                StartDate = today.AddDays(-4),
                EndDate = today.AddDays(10),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(-4),
                        PlannedDistance = 1200,
                        PlannedDuration = 35,
                        Notes = "Catch-up, fingertip drag, and single-arm drills.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 1200,
                            ActualDuration = 35,
                            CompletedOn = today.AddDays(-4),
                            Notes = "Focused on high-elbow catch.",
                            SwimmingPool = clubPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(3),
                        PlannedDistance = 1500,
                        PlannedDuration = 40,
                        Notes = "Flip turns and underwater streamline kick.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Holiday Endurance Camp",
                TrainingGoal = enduranceGoal,
                SwimmingPool = olympicPool,
                StartDate = today.AddDays(10),
                EndDate = today.AddDays(24),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(11),
                        PlannedDistance = 3000,
                        PlannedDuration = 65,
                        Notes = "Long continuous 1000m + pyramid set.",
                        Status = WorkoutStatus.Planned,
                    },
                    new Workout
                    {
                        Date = today.AddDays(14),
                        PlannedDistance = 3200,
                        PlannedDuration = 70,
                        Notes = "Pull + paddles aerobic volume.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Race Pace Taper",
                TrainingGoal = thresholdGoal,
                SwimmingPool = olympicPool,
                StartDate = today.AddDays(25),
                EndDate = today.AddDays(40),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(26),
                        PlannedDistance = 1600,
                        PlannedDuration = 35,
                        Notes = "Short sharp 50m sprints with full recovery.",
                        Status = WorkoutStatus.Planned,
                    },
                    new Workout
                    {
                        Date = today.AddDays(30),
                        PlannedDistance = 1200,
                        PlannedDuration = 30,
                        Notes = "1500m time trial.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Recovery Microcycle",
                SwimmingPool = cityAquaticPool,
                StartDate = today.AddDays(42),
                EndDate = today.AddDays(50),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(43),
                        PlannedDistance = 1500,
                        PlannedDuration = 40,
                        Notes = "Mixed strokes easy aerobic swim.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Autumn Kickoff",
                TrainingGoal = enduranceGoal,
                SwimmingPool = cityAquaticPool,
                StartDate = today.AddDays(-28),
                EndDate = today.AddDays(-14),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(-26),
                        PlannedDistance = 1800,
                        PlannedDuration = 45,
                        Notes = "Baseline distance assessment.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 1800,
                            ActualDuration = 44,
                            CompletedOn = today.AddDays(-26),
                            Notes = "Good aerobic baseline.",
                            SwimmingPool = cityAquaticPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(-21),
                        PlannedDistance = 2000,
                        PlannedDuration = 50,
                        Notes = "Unfinished session from previous block.",
                        Status = WorkoutStatus.Planned,
                    },
                },
            },
            new TrainingPlan
            {
                Title = "Early Season Ramp-Up",
                TrainingGoal = enduranceGoal,
                SwimmingPool = clubPool,
                StartDate = today.AddDays(-40),
                EndDate = today.AddDays(-29),
                UserId = userId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Date = today.AddDays(-39),
                        PlannedDistance = 1500,
                        PlannedDuration = 40,
                        Notes = "Easy return to the water.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 1500,
                            ActualDuration = 39,
                            CompletedOn = today.AddDays(-39),
                            Notes = "Felt fresh and relaxed.",
                            SwimmingPool = clubPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(-35),
                        PlannedDistance = 1800,
                        PlannedDuration = 45,
                        Notes = "Kickboard + pull buoy balance.",
                        Status = WorkoutStatus.Completed,
                        WorkoutResult = new WorkoutResult
                        {
                            ActualDistance = 1850,
                            ActualDuration = 46,
                            CompletedOn = today.AddDays(-35),
                            Notes = "Strong finish on final 200m.",
                            SwimmingPool = clubPool,
                        },
                    },
                    new Workout
                    {
                        Date = today.AddDays(-31),
                        PlannedDistance = 1600,
                        PlannedDuration = 40,
                        Notes = "Optional technique session.",
                        Status = WorkoutStatus.Skipped,
                    },
                },
            },
        };

        dbContext.SwimmingPools.AddRange(cityAquaticPool, olympicPool, clubPool);
        dbContext.TrainingGoals.AddRange(enduranceGoal, thresholdGoal);
        dbContext.TrainingPlans.AddRange(trainingPlans);

        dbContext.SaveChanges();
    }
}
