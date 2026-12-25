using EAVFramework;
using EAVFW.Extensions.Manifest.SDK;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EAVFW.Extensions.DynamicManifest
{
    /// <summary>
    /// SQL Server, with what the databases that were published by earlier versions of this package need.
    /// </summary>
    internal sealed class SqlServerDynamicManifestDatabase : DynamicManifestDatabase
    {
        private const int MigrationTimeout = 300;

        public override void Configure(DbContextOptionsBuilder options, string connectionString, string schema) =>
            options.UseSqlServer(connectionString, sqlServer => sqlServer
                .MigrationsHistoryTable("__MigrationsHistory", schema)
                .EnableRetryOnFailure()
                .CommandTimeout(180));

        /// <summary>The first migration had another name once.</summary>
        public override async Task PrepareAsync(DbContext context, string schema)
        {
            if (string.IsNullOrEmpty(schema))
                return;

            try
            {
                using var command = context.Database.GetDbConnection().CreateCommand();
                command.CommandText = $"UPDATE [{schema}].[__MigrationsHistory] SET [MigrationId] = '{schema}_1_0_0' WHERE[MigrationId] = '{schema}_Initial'";
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                // A manifest that is published for the first time has no history yet.
            }
        }

        public override async Task<string> MigrateAsync(DynamicContext context, ILogger logger)
        {
            var script = context.GetService<IMigrator>().GenerateScript(
                options: MigrationsSqlGenerationOptions.Idempotent | MigrationsSqlGenerationOptions.NoTransactions);

            foreach (var sql in script.Split("GO"))
            {
                using var command = context.Database.GetDbConnection().CreateCommand();
                command.CommandTimeout = MigrationTimeout;
                command.CommandText = TransformExtendedPropertyQuery(sql);
                await command.ExecuteNonQueryAsync();
            }

            return script;
        }

        public override IManifestPermissionGenerator CreatePermissionGenerator(IServiceProvider services) =>
            services.GetRequiredService<IManifestPermissionGenerator>();

        /// <summary>SQL Server finds the table without regard to upper and lower case.</summary>
        public override string GetSystemUsersTable(ManifestDefinition manifest) => SystemUsersTable;

        /// <summary>Lets the description of a column be written again when the column has one.</summary>
        public static string TransformExtendedPropertyQuery(string originalSql)
        {
            // Updated regex to capture the description parameter
            var regex = new Regex(@"EXEC\s+sp_addextendedproperty\s+'MS_Description',\s+([^,]+),\s+'SCHEMA',\s+N'([^']+)',\s+'TABLE',\s+N'([^']+)',\s+'COLUMN',\s+N'([^']+)'\s*;");

            return regex.Replace(originalSql, match =>
            {
                string description = match.Groups[1].Value;  // Capture the description parameter
                string schema = match.Groups[2].Value;
                string tableName = match.Groups[3].Value;
                string columnName = match.Groups[4].Value;

                return $@"
IF NOT EXISTS (
    SELECT NULL 
    FROM SYS.EXTENDED_PROPERTIES 
    WHERE [major_id] = OBJECT_ID('{schema}.{tableName}') 
    AND [name] = N'MS_Description' 
    AND [minor_id] = (
        SELECT [column_id] 
        FROM SYS.COLUMNS 
        WHERE [name] = '{columnName}' 
        AND [object_id] = OBJECT_ID('{schema}.{tableName}')
    )
)
BEGIN
    EXEC sp_addextendedproperty 
        'MS_Description', {description}, 
        'SCHEMA', N'{schema}', 
        'TABLE', N'{tableName}', 
        'COLUMN', N'{columnName}';
END
ELSE
BEGIN
    EXEC sp_updateextendedproperty 
        'MS_Description', {description}, 
        'SCHEMA', N'{schema}', 
        'TABLE', N'{tableName}', 
        'COLUMN', N'{columnName}';
END";
            });
        }
    }
}
