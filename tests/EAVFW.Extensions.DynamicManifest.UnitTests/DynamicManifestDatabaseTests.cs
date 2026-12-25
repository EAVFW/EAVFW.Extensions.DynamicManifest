using EAVFramework.DataSources;
using EAVFramework.DataSources.PostgreSql;
using EAVFramework.DataSources.Sqlite;
using EAVFramework.DataSources.SqlServer;
using EAVFW.Extensions.Manifest.SDK;
using Microsoft.EntityFrameworkCore;
using System;

namespace EAVFW.Extensions.DynamicManifest.UnitTests
{
    [TestClass]
    public class DynamicManifestDatabaseTests
    {
        [TestMethod]
        public void SqliteIsRefusedBecauseItHasNoSchemas()
        {
            var exception = Assert.ThrowsException<NotSupportedException>(() => DynamicManifestDatabase.For(new SqliteDataSource()));

            StringAssert.Contains(exception.Message, "Sqlite has no schemas");
        }

        [TestMethod]
        public void AnyDataSourceWithoutSchemasIsRefused()
        {
            var exception = Assert.ThrowsException<NotSupportedException>(() => DynamicManifestDatabase.For(new SourceWithoutSchemas()));

            StringAssert.Contains(exception.Message, "Files has no schemas");
        }

        [TestMethod]
        public void SqlServerAndPostgreSqlAreAccepted()
        {
            Assert.IsNotNull(DynamicManifestDatabase.For(SqlServerDataSource.Instance));
            Assert.IsNotNull(DynamicManifestDatabase.For(new PostgreSqlDataSource()));
        }

        private sealed class SourceWithoutSchemas : DataSourceSchema, IEAVDataSource
        {
            public string Name => "Files";

            public string ProviderName => "Files";

            public DataSourceSchema Schema => this;

            public DataSourceRuntime Runtime => throw new NotSupportedException();

            public override bool SupportsSchemas => false;

            public void Configure(DbContextOptionsBuilder options, string connectionString, string schema) =>
                throw new NotSupportedException();

            public override IManifestPermissionGenerator CreatePermissionGenerator(IParameterGenerator parameters) =>
                throw new NotSupportedException();
        }
    }
}
