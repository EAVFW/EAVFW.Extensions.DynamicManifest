using EAVFramework;
using EAVFramework.Shared;
using EAVFW.Extensions.Documents;
using EAVFW.Extensions.SecurityModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using JsonPropertyName = System.Text.Json.Serialization.JsonPropertyNameAttribute;
using System.Security.Claims;
using ExpressionEngine;
using EAVFramework.Endpoints;
using EAVFW.Extensions.Manifest.SDK;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;
using EAVFramework.DataSources;
using EAVFramework.DataSources.PostgreSql;
using EAVFramework.DataSources.SqlServer;

namespace EAVFW.Extensions.DynamicManifest.UnitTests
{
    [Serializable()]
    [Entity(LogicalName = "document", SchemaName = "Document", CollectionSchemaName = "Documents", IsBaseClass = false)]
    [EntityDTO(LogicalName = "document", Schema = "dbo")]
    public partial class Document : BaseOwnerEntity<Identity>, IDocumentEntity, IAuditFields
    {
        public Document()
        {
        }

        [DataMember(Name = "name")]
        [JsonProperty("name")]
        [JsonPropertyName("name")]
        [PrimaryField()]
        public String Name { get; set; }

        [DataMember(Name = "size")]
        [JsonProperty("size")]
        [JsonPropertyName("size")]
        public Int32? Size { get; set; }

        [DataMember(Name = "container")]
        [JsonProperty("container")]
        [JsonPropertyName("container")]
        public String Container { get; set; }

        [DataMember(Name = "path")]
        [JsonProperty("path")]
        [JsonPropertyName("path")]
        public String Path { get; set; }

        [DataMember(Name = "contenttype")]
        [JsonProperty("contenttype")]
        [JsonPropertyName("contenttype")]
        public String ContentType { get; set; }

        [DataMember(Name = "compressed")]
        [JsonProperty("compressed")]
        [JsonPropertyName("compressed")]
        public Boolean? Compressed { get; set; }

        [DataMember(Name = "data")]
        [JsonProperty("data")]
        [JsonPropertyName("data")]
        public Byte[] Data { get; set; }

        [InverseProperty("Manifest")]
        [JsonProperty("forms")]
        [JsonPropertyName("forms")]
        public ICollection<Form> Forms { get; set; }



    }

    [Serializable()]
    [Entity(LogicalName = "identity", SchemaName = "Identity", CollectionSchemaName = "Identities", IsBaseClass = true)]
    [EntityDTO(LogicalName = "identity", Schema = "dbo")]
    public partial class Identity : BaseOwnerEntity<Identity>, IAuditFields, IIdentity
    {
        public Identity()
        {
        }

        [DataMember(Name = "name")]
        [JsonProperty("name")]
        [JsonPropertyName("name")]
        [PrimaryField()]
        public String Name { get; set; }

        [InverseProperty("Owner")]
        [JsonProperty("owneridentities")]
        [JsonPropertyName("owneridentities")]
        public ICollection<Identity> OwnerIdentities { get; set; }

        [InverseProperty("ModifiedBy")]
        [JsonProperty("modifiedbyidentities")]
        [JsonPropertyName("modifiedbyidentities")]
        public ICollection<Identity> ModifiedByIdentities { get; set; }

        [InverseProperty("CreatedBy")]
        [JsonProperty("createdbyidentities")]
        [JsonPropertyName("createdbyidentities")]
        public ICollection<Identity> CreatedByIdentities { get; set; }

        [InverseProperty("Owner")]
        [JsonProperty("ownerdocuments")]
        [JsonPropertyName("ownerdocuments")]
        public ICollection<Document> OwnerDocuments { get; set; }

        [InverseProperty("ModifiedBy")]
        [JsonProperty("modifiedbydocuments")]
        [JsonPropertyName("modifiedbydocuments")]
        public ICollection<Document> ModifiedByDocuments { get; set; }

        [InverseProperty("CreatedBy")]
        [JsonProperty("createdbydocuments")]
        [JsonPropertyName("createdbydocuments")]
        public ICollection<Document> CreatedByDocuments { get; set; }



        [InverseProperty("Owner")]
        [JsonProperty("ownerforms")]
        [JsonPropertyName("ownerforms")]
        public ICollection<Form> OwnerForms { get; set; }

        [InverseProperty("ModifiedBy")]
        [JsonProperty("modifiedbyforms")]
        [JsonPropertyName("modifiedbyforms")]
        public ICollection<Form> ModifiedByForms { get; set; }

        [InverseProperty("CreatedBy")]
        [JsonProperty("createdbyforms")]
        [JsonPropertyName("createdbyforms")]
        public ICollection<Form> CreatedByForms { get; set; }



    }

    [Serializable()]
    [Entity(LogicalName = "form", SchemaName = "Form", CollectionSchemaName = "Forms", IsBaseClass = false)]
    [EntityDTO(LogicalName = "form", Schema = "dbo")]
    public partial class Form : BaseOwnerEntity<Identity>, 
        IDynamicManifestEntity<Document>, IAuditFields, IHasAdminEmail
    {
        public Form()
        {
        }

        [DataMember(Name = "name")]
        [JsonProperty("name")]
        [JsonPropertyName("name")]
        [PrimaryField()]
        public String Name { get; set; }

        [DataMember(Name = "adminemail")]
        [JsonProperty("adminemail")]
        [JsonPropertyName("adminemail")]
        
        public String AdminEmail { get; set; }


        [DataMember(Name = "schema")]
        [JsonProperty("schema")]
        [JsonPropertyName("schema")]
        public String Schema { get; set; }

        [DataMember(Name = "version")]
        [JsonProperty("version")]
        [JsonPropertyName("version")]
        public String Version { get; set; }


 



        [DataMember(Name = "manifestid")]
        [JsonProperty("manifestid")]
        [JsonPropertyName("manifestid")]
        public Guid? ManifestId { get; set; }

        [ForeignKey("ManifestId")]
        [JsonProperty("manifest")]
        [JsonPropertyName("manifest")]
        [DataMember(Name = "manifest")]
        public Document Manifest { get; set; }

       
      
       



    }

    [EntityInterface(EntityKey = "Contact")]
    [EntityInterface(EntityKey = "System User")]

    public interface IUserOrContact
    {
        public string Email { get; set; }
        public string Name { get; set; }

        //  public Guid Id { get; set; }
    }

    public class MyDynamicContext : DynamicManifestContext<DynamicContext,Form, Document>
    {
        protected MyDynamicContext(DynamicManifestContextFeature<DynamicContext,MyDynamicContext, Form, Document> feature,
            DbContextOptions<MyDynamicContext> options,
            IOptions<DynamicContextOptions> modelOptions,
            IMigrationManager migrationManager,
            ILogger logger) : base(options, feature, logger)
        {

        }
    }
    [TestClass]
    public class UnitTest1
    {
        /// <summary>
        /// SQL Server on this machine, unless the environment has a <c>ConnectionStrings__ApplicationDB</c>
        /// and says <c>DataSource=PostgreSql</c>. The database is created again by every test.
        /// </summary>
        private static IEAVDataSource GetDataSource(IConfiguration configuration) =>
            configuration["DataSource"] == "PostgreSql" ? new PostgreSqlDataSource() : SqlServerDataSource.Instance;

        public async Task<(IServiceProvider, Guid, ClaimsPrincipal)> Setup()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:ApplicationDB"] = "Server=127.0.0.1; Initial Catalog=DynManifest; User ID=sa; Password=Bigs3cRet; TrustServerCertificate=True",
                })
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging();
            services.AddManifestSDK<DataClientParameterGenerator>();

            services.AddCodeServices();

            services.AddEAVFramework<DynamicContext>()
                .AddDocumentPlugins<DynamicContext, Document>()
                .WithAuditFieldsPlugins<DynamicContext, Identity>();

            services.AddExpressionEngine();

            services.AddOptions<DynamicContextOptions>().Configure((o) =>
            {
                o.Manifests = new[]
                {
                   JToken.Parse(System.IO.File.ReadAllText("specs/dynamicmodelmanifest.json"))
                };
                o.Schema = "dbo";

                o.EnableDynamicMigrations = true;
                o.Namespace = "DummyNamespace";
                //o.DTOBaseClasses = new[] { typeof(BaseOwnerEntity<Model.Identity>), typeof(BaseIdEntity<Model.Identity>) };
                o.DTOAssembly = typeof(UnitTest1).Assembly;
                o.DTOBaseInterfaces = new[] { typeof(IAuditFields), typeof(IHasAdminEmail) }; 
            });
            //services.AddEntityFrameworkSqlServer();
            services.AddDbContext<DynamicContext>((sp, optionsBuilder) =>
            {

                GetDataSource(configuration).Configure(optionsBuilder, configuration.GetConnectionString("ApplicationDB"), "dbo");
                optionsBuilder.EnableSensitiveDataLogging();
                optionsBuilder.EnableDetailedErrors();

                optionsBuilder.ReplaceService<IMigrationsAssembly, DbSchemaAwareMigrationAssembly>();

                optionsBuilder.ReplaceService<IModelCacheKeyFactory, DynamicContextModelCacheKeyFactory>();
            });
            services.AddDynamicManifest<Form, Document>();

            var rootServiceProvider = services.BuildServiceProvider();

            var options = new DbContextOptionsBuilder<DbContext>();
            GetDataSource(configuration).Configure(options, configuration.GetConnectionString("ApplicationDB"), "dbo");
            options.ReplaceService<IModelCacheKeyFactory, ModelCacheKeyFactory>();

            using (var database = new DbContext(options.Options))
            {
                var creator = database.GetService<IRelationalDatabaseCreator>();
                await creator.EnsureDeletedAsync();
                await creator.CreateAsync();
            }

            var principalId = Guid.Parse("1b714972-8d0a-4feb-b166-08d93c6ae328");
            var prinpal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[] {
                                   new Claim("sub", principalId.ToString())
                                }, EAVFramework.Constants.DefaultCookieAuthenticationScheme));

            using (var scope = rootServiceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<EAVFramework.Endpoints.EAVDBContext<DynamicContext>>();
                 
                await ctx.MigrateAsync();

               
            }

            using (var scope = rootServiceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<EAVFramework.Endpoints.EAVDBContext<DynamicContext>>();

                
                ctx.Context.Add(new Identity
                {
                    Id = principalId,
                    Name = "Test User"


                });
                await ctx.SaveChangesAsync(prinpal);

            }


           

            return (rootServiceProvider, principalId, prinpal);
        }

        [TestMethod]
        [DeploymentItem(@"specs/manifest.cdm.json")]
        public async Task TestCMDFile()
        {
            var (rootServiceProvider, principalId, prinpal) = await Setup();


            var test = JToken.Parse(File.ReadAllText("specs/manifest.cdm.json"));
            var enrich = rootServiceProvider.GetService<IManifestEnricher>();

            var a = await enrich.LoadJsonDocumentAsync(test,"",NullLogger.Instance);
            var b = a.ToString();

            Guid? formid = await CreateFormAsync(rootServiceProvider, prinpal, new Form
            {
                Schema = "BK-001",
                Name = "Test Form",
                AdminEmail ="poul@kjeldager.com",
                Manifest = new Document
                {
                    Name = "manifest.json",
                    Container = "manifests",
                    Compressed = false,
                    Data = File.ReadAllBytes("specs/manifest.cdm.json")
                }
            });

            await PublishAsync(rootServiceProvider, formid,true,true);

        }
           
        [TestMethod]
        [DeploymentItem(@"specs/dynamicmodelmanifest.sql")]
        [DeploymentItem(@"specs/dyn_form_manifest_1_0_0.json")]
        [DeploymentItem(@"specs/dyn_form_manifest_1_0_1.json")]
        public async Task TestNoSchemaName()
        {
            var (rootServiceProvider, principalId, prinpal) = await Setup();




            Guid? formid = await CreateFormAsync(rootServiceProvider, prinpal, new Form
            {
                //  Schema = "BK-001",
                Name = "Test Form",

                Manifest = new Document
                {
                    Name = "manifest.json",
                    Container = "manifests",
                    Compressed = false,
                    Data = File.ReadAllBytes("specs/dyn_form_manifest_1_0_0.json")
                }
            });

            await PublishAsync(rootServiceProvider, formid);
            await UpdateForm(rootServiceProvider, prinpal, formid, (form,ctx) => { form.Schema = "BK-001"; });

            await PublishAsync(rootServiceProvider, formid); //Nothing happens here as version has not changed.



            await UpdateForm(rootServiceProvider, prinpal, formid, (form,ctx) => {
                form.Manifest = ctx.Context.Find<Document>(form.ManifestId);
                form.Manifest.Compressed = false;
                form.Manifest.Data = File.ReadAllBytes("specs/dyn_form_manifest_1_0_1.json");

                });

            await PublishAsync(rootServiceProvider, formid); //Nothing happens here as version has not changed.

        }

        [TestMethod]
        public async Task APublishedManifestGetsTablesInItsOwnSchema()
        {
            var (services, _, principal) = await Setup();
            var manifest = new Document { Name = "manifest.json", Container = "manifests" };
            await manifest.SaveJsonAsync(CreateManifest("name"));
            var id = await CreateFormAsync(services, principal, new Form { Schema = "BK-001", Name = "Test Form", Manifest = manifest });

            await PublishAsync(services, id);
            CollectionAssert.AreEqual(new[] { "Id", "Name" }, await GetColumnsAsync(services, "BK-001", "Answers"));

            await UpdateForm(services, principal, id, (form, ctx) =>
            {
                var document = ctx.Context.Find<Document>(form.ManifestId);
                var version = JToken.Parse(document.LoadJsonAsync().GetAwaiter().GetResult().ToString())["version"];
                var next = CreateManifest("name", "city");
                next["version"] = version;
                document.SaveJsonAsync(next).GetAwaiter().GetResult();
            });
            await PublishAsync(services, id);

            CollectionAssert.AreEqual(new[] { "City", "Id", "Name" }, await GetColumnsAsync(services, "BK-001", "Answers"));
        }

        /// <summary>A row that no app has saved has a row version of zeros in PostgreSQL.</summary>
        [TestMethod]
        public async Task ADocumentWithoutARowVersionIsLoaded()
        {
            var (services, _, _) = await Setup();
            using var scope = services.CreateScope();
            var database = scope.ServiceProvider.GetRequiredService<EAVDBContext<DynamicContext>>();
            var feature = scope.ServiceProvider.GetRequiredService<DynamicManifestContextFeature<DynamicContext, DynamicManifestContext<DynamicContext, Form, Document>, Form, Document>>();
            var manifest = new Document { Id = Guid.NewGuid(), Name = "manifest.json", Container = "manifests", RowVersion = new byte[8] };
            await manifest.SaveJsonAsync(CreateManifest("name"));
            var form = new Form { Id = Guid.NewGuid(), Schema = "BK-001", Name = "Test Form", Manifest = manifest };
            database.Context.Attach(form);

            await feature.LoadAsync(database, form.Id, loadAllVersions: true);

            Assert.AreEqual("1.0.0", feature.Version.ToString());
        }

        private static JObject CreateManifest(params string[] textAttributes)
        {
            var attributes = new JObject
            {
                ["Id"] = JObject.Parse("""{ "isPrimaryKey": true, "schemaName": "Id", "logicalName": "id", "type": { "type": "guid" } }""")
            };

            foreach (var name in textAttributes)
            {
                var schemaName = char.ToUpperInvariant(name[0]) + name[1..];
                attributes[schemaName] = new JObject
                {
                    ["schemaName"] = schemaName,
                    ["logicalName"] = name,
                    ["type"] = new JObject { ["type"] = "string", ["maxLength"] = 100 }
                };
            }

            return new JObject
            {
                ["version"] = "1.0.0",
                ["entities"] = new JObject
                {
                    ["Answer"] = new JObject
                    {
                        ["pluralName"] = "Answers",
                        ["schemaName"] = "Answer",
                        ["logicalName"] = "answer",
                        ["collectionSchemaName"] = "Answers",
                        ["attributes"] = attributes
                    }
                }
            };
        }

        private static async Task<string[]> GetColumnsAsync(IServiceProvider services, string schema, string table)
        {
            using var scope = services.CreateScope();
            var connection = scope.ServiceProvider.GetRequiredService<DynamicContext>().Database.GetDbConnection();
            await connection.OpenAsync();

            var columns = await connection.GetSchemaAsync("Columns", new[] { null, schema, table });
            return columns.Rows.Cast<DataRow>().Select(row => (string)row["column_name"]).OrderBy(name => name, StringComparer.Ordinal).ToArray();
        }

        private static async Task UpdateForm(IServiceProvider rootServiceProvider, ClaimsPrincipal prinpal, Guid? formid, Action<Form, EAVDBContext<DynamicContext>> change)
        {
            using (var scope = rootServiceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {

                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<EAVFramework.Endpoints.EAVDBContext<DynamicContext>>();

                var form = await ctx.Context.FindAsync<Form>(formid.Value);

                change(form,ctx);

                await ctx.SaveChangesAsync(prinpal);

            }
        }

        private static async Task PublishAsync(IServiceProvider rootServiceProvider, Guid? formid,bool enrich=false, bool initScript=false)
        {
            using (var scope = rootServiceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {

                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<EAVFramework.Endpoints.EAVDBContext<DynamicContext>>();
                 
                var publisher = sp.GetRequiredService<PublishDynamicManifestAction<DynamicContext, DynamicManifestContext<DynamicContext,Form, Document>, DynamicManifestContextFeature<DynamicContext,DynamicManifestContext<DynamicContext,Form, Document>, Form, Document>, Form, Document>>();

                await publisher.PublishAsync(formid.Value, null, enrich, initScript);

            }
        }

        private static async Task<Guid?> CreateFormAsync(IServiceProvider rootServiceProvider, ClaimsPrincipal prinpal, Form form)
        {
            Guid? formid = null;
            using (var scope = rootServiceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<EAVFramework.Endpoints.EAVDBContext<DynamicContext>>();


                ctx.Context.Add(form);
                await ctx.SaveChangesAsync(prinpal);
                formid = form.Id;
            }

            return formid;
        }
    }
}