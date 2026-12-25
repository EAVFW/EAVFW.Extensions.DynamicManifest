using EAVFramework;
using EAVFramework.DataSources;
using EAVFW.Extensions.Manifest.SDK;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EAVFW.Extensions.DynamicManifest
{
    /// <summary>
    /// Leaves everything to the <see cref="IEAVDataSource"/>.
    /// </summary>
    internal sealed class DataSourceDynamicManifestDatabase(IEAVDataSource dataSource) : DynamicManifestDatabase
    {
        public override void Configure(DbContextOptionsBuilder options, string connectionString, string schema) =>
            dataSource.Configure(options, connectionString, schema);

        public override async Task<string> MigrateAsync(DynamicContext context, ILogger logger)
        {
            await dataSource.Schema.MigrateAsync(context, logger);

            return dataSource.Schema.GenerateScript(context, MigrationsSqlGenerationOptions.Idempotent | MigrationsSqlGenerationOptions.NoTransactions);
        }

        public override IManifestPermissionGenerator CreatePermissionGenerator(IServiceProvider services) =>
            dataSource.Schema.CreatePermissionGenerator(services.GetRequiredService<IParameterGenerator>());

        public override string GetSystemUsersTable(ManifestDefinition manifest) =>
            manifest.Entities.Values.Select(entity => entity.CollectionSchemaName)
                .First(name => string.Equals(name, SystemUsersTable, StringComparison.OrdinalIgnoreCase));
    }
}
