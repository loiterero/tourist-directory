using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace MainForm
{
    internal static class SqlDatabase
    {
        private static readonly object InitializationLock = new object();
        private static bool _initialized;

        public static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            lock (InitializationLock)
            {
                if (_initialized)
                {
                    return;
                }

                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["SqlServer"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new ConfigurationErrorsException("Add a SqlServer connection string to App.config.");
                }

                var builder = new SqlConnectionStringBuilder(settings.ConnectionString)
                {
                    InitialCatalog = "master"
                };
                string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "Setup.sql");
                if (!File.Exists(scriptPath))
                {
                    throw new FileNotFoundException("The SQL setup script was not copied to the application folder.", scriptPath);
                }

                string script = File.ReadAllText(scriptPath);
                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    connection.Open();
                    foreach (string batch in Regex.Split(script, @"(?im)^\s*GO\s*(?:--.*)?$") )
                    {
                        if (string.IsNullOrWhiteSpace(batch))
                        {
                            continue;
                        }

                        using (var command = new SqlCommand(batch, connection))
                        {
                            command.CommandTimeout = 60;
                            command.ExecuteNonQuery();
                        }
                    }
                }

                _initialized = true;
            }
        }

        public static SqlConnection OpenTouristDirectoryConnection()
        {
            EnsureInitialized();
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["SqlServer"];
            var builder = new SqlConnectionStringBuilder(settings.ConnectionString)
            {
                InitialCatalog = "TouristDirectory"
            };
            var connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            return connection;
        }

        public static DataTable GetDestinations(string search, string category)
        {
            const string sql = @"
SELECT ROW_NUMBER() OVER (ORDER BY Name, Location, Id) AS DisplayId,
       Id, Name, Location, Category, Description, ImageFileName, CreatedAt
FROM dbo.Destinations
WHERE (@Search = N'' OR Name LIKE @Pattern OR Location LIKE @Pattern
       OR Category LIKE @Pattern OR ISNULL(Description, N'') LIKE @Pattern OR ISNULL(ImageFileName, N'') LIKE @Pattern)
  AND (@Category = N'' OR Category = @Category)
ORDER BY Name, Location, Id;";

            var results = new DataTable();
            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                string term = (search ?? string.Empty).Trim();
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = term;
                command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 250).Value = "%" + term + "%";
                command.Parameters.Add("@Category", SqlDbType.NVarChar, 80).Value = category ?? string.Empty;
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(results);
                }
            }

            return results;
        }

        public static DataTable GetAllDestinations()
        {
            return GetDestinations(string.Empty, string.Empty);
        }

        public static void RegisterVisitor(int destinationId, string visitorName, string contactNumber, DateTime visitDate, int guests)
        {
            const string sql = @"
INSERT INTO dbo.VisitorRegistrations (DestinationId, VisitorName, ContactNumber, VisitDate, Guests)
SELECT @DestinationId, @VisitorName, @ContactNumber, @VisitDate, @Guests
WHERE EXISTS (SELECT 1 FROM dbo.Destinations WHERE Id = @DestinationId);";

            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DestinationId", SqlDbType.Int).Value = destinationId;
                command.Parameters.Add("@VisitorName", SqlDbType.NVarChar, 150).Value = visitorName.Trim();
                command.Parameters.Add("@ContactNumber", SqlDbType.NVarChar, 50).Value = contactNumber.Trim();
                command.Parameters.Add("@VisitDate", SqlDbType.Date).Value = visitDate.Date;
                command.Parameters.Add("@Guests", SqlDbType.Int).Value = guests;

                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("The selected destination no longer exists. Refresh the catalogue and try again.");
                }
            }
        }

        public static DataTable GetVisitorRegistrations()
        {
            const string sql = @"
SELECT registrations.Id, registrations.DestinationId, registrations.VisitorName, registrations.ContactNumber,
       destinations.Name AS Destination, registrations.VisitDate, registrations.Guests,
       registrations.Status, registrations.RegisteredAt
FROM dbo.VisitorRegistrations AS registrations
INNER JOIN dbo.Destinations AS destinations ON destinations.Id = registrations.DestinationId
ORDER BY registrations.RegisteredAt DESC, registrations.Id DESC;";

            var results = new DataTable();
            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(results);
            }

            return results;
        }

        public static void UpdateVisitorRegistration(int id, int destinationId, string visitorName, string contactNumber,
            DateTime visitDate, int guests, string status)
        {
            const string sql = @"
UPDATE dbo.VisitorRegistrations
SET DestinationId = @DestinationId, VisitorName = @VisitorName, ContactNumber = @ContactNumber,
    VisitDate = @VisitDate, Guests = @Guests, Status = @Status
WHERE Id = @Id;";

            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                command.Parameters.Add("@DestinationId", SqlDbType.Int).Value = destinationId;
                command.Parameters.Add("@VisitorName", SqlDbType.NVarChar, 150).Value = visitorName.Trim();
                command.Parameters.Add("@ContactNumber", SqlDbType.NVarChar, 50).Value = contactNumber.Trim();
                command.Parameters.Add("@VisitDate", SqlDbType.Date).Value = visitDate.Date;
                command.Parameters.Add("@Guests", SqlDbType.Int).Value = guests;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status.Trim();
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("The selected registration no longer exists.");
                }
            }
        }

        public static void DeleteVisitorRegistration(int id)
        {
            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand("DELETE FROM dbo.VisitorRegistrations WHERE Id = @Id;", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("The selected registration no longer exists.");
                }
            }
        }

        public static void AddDestination(string name, string location, string category, string description, string imageFileName)
        {
            ExecuteDestinationCommand(@"
INSERT INTO dbo.Destinations (Name, Location, Category, Description, ImageFileName)
VALUES (@Name, @Location, @Category, @Description, @ImageFileName);", null, name, location, category, description, imageFileName);
        }

        public static void UpdateDestination(int id, string name, string location, string category, string description, string imageFileName)
        {
            ExecuteDestinationCommand(@"
UPDATE dbo.Destinations
SET Name = @Name, Location = @Location, Category = @Category,
    Description = @Description, ImageFileName = @ImageFileName, UpdatedAt = SYSUTCDATETIME()
WHERE Id = @Id;", id, name, location, category, description, imageFileName);
        }

        public static void DeleteDestination(int id)
        {
            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand("DELETE FROM dbo.Destinations WHERE Id = @Id;", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("The selected destination no longer exists.");
                }
            }
        }

        private static void ExecuteDestinationCommand(string sql, int? id, string name, string location, string category, string description, string imageFileName)
        {
            using (SqlConnection connection = OpenTouristDirectoryConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                if (id.HasValue)
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id.Value;
                }

                command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = name;
                command.Parameters.Add("@Location", SqlDbType.NVarChar, 150).Value = location;
                command.Parameters.Add("@Category", SqlDbType.NVarChar, 80).Value = category;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value =
                    string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim();
                command.Parameters.Add("@ImageFileName", SqlDbType.NVarChar, 260).Value =
                    string.IsNullOrWhiteSpace(imageFileName) ? (object)DBNull.Value : imageFileName.Trim();

                if (command.ExecuteNonQuery() == 0 && id.HasValue)
                {
                    throw new InvalidOperationException("The selected destination no longer exists.");
                }
            }
        }
    }
}
