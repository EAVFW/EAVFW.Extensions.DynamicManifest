using EAVFramework;
using EAVFramework.DataSources;
using EAVFramework.DataSources.SqlServer;
using EAVFW.Extensions.Manifest.SDK;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace EAVFW.Extensions.DynamicManifest
{
    /// <summary>
    /// The database of a dynamic manifest, of the same kind as the one of the app it belongs to.
    /// </summary>
    internal abstract class DynamicManifestDatabase
    {
        /// <summary>The name of the table with system users, whatever its casing in the manifest.</summary>
        protected const string SystemUsersTable = "systemusers";

        /// <summary>Points a context at the database.</summary>
        public abstract void Configure(DbContextOptionsBuilder options, string connectionString, string schema);

        /// <summary>Changes what earlier versions of this package have left in the database.</summary>
        public virtual Task PrepareAsync(DbContext context, string schema) => Task.CompletedTask;

        /// <summary>Brings the tables up to the latest manifest of the context, and returns the script for it.</summary>
        public abstract Task<string> MigrateAsync(DynamicContext context, ILogger logger);

        public abstract IManifestPermissionGenerator CreatePermissionGenerator(IServiceProvider services);

        /// <summary>The table with system users, as the permission script must write it.</summary>
        public abstract string GetSystemUsersTable(ManifestDefinition manifest);

        public static DynamicManifestDatabase For(IEAVDataSource dataSource)
        {
            if (!dataSource.Schema.SupportsSchemas)
                throw new NotSupportedException(
                    $"The tables of a dynamic manifest are kept in a database schema of their own, and {dataSource.Name} has no schemas. " +
                    "Use SQL Server or PostgreSQL for an app with dynamic manifests.");

            return dataSource is SqlServerDataSource
                ? new SqlServerDynamicManifestDatabase()
                : new DataSourceDynamicManifestDatabase(dataSource);
        }
    }
}
