# Tourist Destination Directory

This WinForms app stores destinations in SQL Server and visitor feedback in MongoDB. SSMS is the management client; the app connects to the SQL Server engine, not to SSMS.

## Database setup

1. Install/start SQL Server (the default connection targets Visual Studio LocalDB) and MongoDB on the machine.
2. Restore NuGet packages in Visual Studio. The project uses MongoDB.Driver.
3. Run the app. On its first SQL Server connection, it executes `MainForm\Database\Setup.sql` to create the `TouristDirectory` database and `Destinations` table. The script also inserts one row for each of the 10 image assets in `MainForm\Images`, including destination name, location, category, short description, and image filename. Seeding is idempotent; existing destinations with the same name are left unchanged.
4. Add, update, and delete destinations from the Destinations screen. On the dashboard, enter visitor details and click a destination card's Register button to save a visit. Use Registered visitors to view saved registrations and return to the dashboard.
5. Submit feedback from the Visitor Feedback screen. The selected destination's photo appears on its card. Click View feedback table to open saved MongoDB feedback in its own screen; use Back to feedback to return.

To use a different SQL Server, update the `SqlServer` connection string in `MainForm\App.config`. Update `MongoConnectionString`, `MongoDatabase`, and `MongoFeedbackCollection` there to select the MongoDB endpoint and collection. The SQL login must have permission to create a database and its tables.