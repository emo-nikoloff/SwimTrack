using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimTrack.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameTrainingGoalAndSwimmingPoolTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SwimmingPool_AspNetUsers_UserId",
                table: "SwimmingPool");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingGoal_AspNetUsers_UserId",
                table: "TrainingGoal");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlans_SwimmingPool_SwimmingPoolId",
                table: "TrainingPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlans_TrainingGoal_TrainingGoalId",
                table: "TrainingPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutResults_SwimmingPool_SwimmingPoolId",
                table: "WorkoutResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingGoal",
                table: "TrainingGoal");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SwimmingPool",
                table: "SwimmingPool");

            migrationBuilder.RenameTable(
                name: "TrainingGoal",
                newName: "TrainingGoals");

            migrationBuilder.RenameTable(
                name: "SwimmingPool",
                newName: "SwimmingPools");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingGoal_UserId",
                table: "TrainingGoals",
                newName: "IX_TrainingGoals_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SwimmingPool_UserId",
                table: "SwimmingPools",
                newName: "IX_SwimmingPools_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingGoals",
                table: "TrainingGoals",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SwimmingPools",
                table: "SwimmingPools",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SwimmingPools_AspNetUsers_UserId",
                table: "SwimmingPools",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingGoals_AspNetUsers_UserId",
                table: "TrainingGoals",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlans_SwimmingPools_SwimmingPoolId",
                table: "TrainingPlans",
                column: "SwimmingPoolId",
                principalTable: "SwimmingPools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlans_TrainingGoals_TrainingGoalId",
                table: "TrainingPlans",
                column: "TrainingGoalId",
                principalTable: "TrainingGoals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutResults_SwimmingPools_SwimmingPoolId",
                table: "WorkoutResults",
                column: "SwimmingPoolId",
                principalTable: "SwimmingPools",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SwimmingPools_AspNetUsers_UserId",
                table: "SwimmingPools");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingGoals_AspNetUsers_UserId",
                table: "TrainingGoals");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlans_SwimmingPools_SwimmingPoolId",
                table: "TrainingPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlans_TrainingGoals_TrainingGoalId",
                table: "TrainingPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutResults_SwimmingPools_SwimmingPoolId",
                table: "WorkoutResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingGoals",
                table: "TrainingGoals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SwimmingPools",
                table: "SwimmingPools");

            migrationBuilder.RenameTable(
                name: "TrainingGoals",
                newName: "TrainingGoal");

            migrationBuilder.RenameTable(
                name: "SwimmingPools",
                newName: "SwimmingPool");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingGoals_UserId",
                table: "TrainingGoal",
                newName: "IX_TrainingGoal_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SwimmingPools_UserId",
                table: "SwimmingPool",
                newName: "IX_SwimmingPool_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingGoal",
                table: "TrainingGoal",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SwimmingPool",
                table: "SwimmingPool",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SwimmingPool_AspNetUsers_UserId",
                table: "SwimmingPool",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingGoal_AspNetUsers_UserId",
                table: "TrainingGoal",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlans_SwimmingPool_SwimmingPoolId",
                table: "TrainingPlans",
                column: "SwimmingPoolId",
                principalTable: "SwimmingPool",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlans_TrainingGoal_TrainingGoalId",
                table: "TrainingPlans",
                column: "TrainingGoalId",
                principalTable: "TrainingGoal",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutResults_SwimmingPool_SwimmingPoolId",
                table: "WorkoutResults",
                column: "SwimmingPoolId",
                principalTable: "SwimmingPool",
                principalColumn: "Id");
        }
    }
}
