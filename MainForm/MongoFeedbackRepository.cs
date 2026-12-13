using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MainForm
{
    internal static class VisitorInputValidation
    {
        public static bool IsLettersAndSpaces(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.All(character => char.IsLetter(character) || character == ' ');
        }

        public static bool IsElevenDigits(string value)
        {
            return value != null && value.Length == 11 && value.All(character => character >= '0' && character <= '9');
        }

        public static void RestrictNameKeyPress(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        public static void RestrictContactKeyPress(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }
    }

    internal sealed class MongoFeedbackRepository
    {
        private readonly IMongoCollection<BsonDocument> _feedback;

        public MongoFeedbackRepository()
        {
            string connectionString = ConfigurationManager.AppSettings["MongoConnectionString"];
            string databaseName = ConfigurationManager.AppSettings["MongoDatabase"];
            string collectionName = ConfigurationManager.AppSettings["MongoFeedbackCollection"];
            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(databaseName) || string.IsNullOrWhiteSpace(collectionName))
            {
                throw new ConfigurationErrorsException("Set MongoConnectionString, MongoDatabase, and MongoFeedbackCollection in App.config.");
            }

            var client = new MongoClient(connectionString);
            _feedback = client.GetDatabase(databaseName).GetCollection<BsonDocument>(collectionName);
        }

        public void Add(string destination, string visitorName, string contactNumber, int rating, string[] tags, string comment)
        {
            var document = new BsonDocument
            {
                { "destination", destination },
                { "visitorName", visitorName.Trim() },
                { "contactNumber", contactNumber },
                { "rating", rating },
                { "tags", new BsonArray(tags) },
                { "comment", comment ?? string.Empty },
                { "submittedUtc", DateTime.UtcNow }
            };

            _feedback.InsertOne(document);
        }

        public void Update(string id, string destination, string visitorName, string contactNumber, int rating, string[] tags, string comment)
        {
            ObjectId objectId;
            if (!ObjectId.TryParse(id, out objectId))
            {
                throw new ArgumentException("The selected feedback ID is invalid.", "id");
            }

            var update = Builders<BsonDocument>.Update
                .Set("destination", destination)
                .Set("visitorName", visitorName.Trim())
                .Set("contactNumber", contactNumber)
                .Set("rating", rating)
                .Set("tags", new BsonArray(tags))
                .Set("comment", comment ?? string.Empty);
            UpdateResult result = _feedback.UpdateOne(Builders<BsonDocument>.Filter.Eq("_id", objectId), update);
            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException("The selected feedback no longer exists.");
            }
        }

        public void Delete(string id)
        {
            ObjectId objectId;
            if (!ObjectId.TryParse(id, out objectId))
            {
                throw new ArgumentException("The selected feedback ID is invalid.", "id");
            }

            DeleteResult result = _feedback.DeleteOne(Builders<BsonDocument>.Filter.Eq("_id", objectId));
            if (result.DeletedCount == 0)
            {
                throw new InvalidOperationException("The selected feedback no longer exists.");
            }
        }

        public DataTable GetAll(out double averageRating, out int count)
        {
            var documents = _feedback.Find(new BsonDocument())
                .Sort(Builders<BsonDocument>.Sort.Descending("submittedUtc"))
                .ToList();
            var table = new DataTable();
            table.Columns.Add("DisplayId", typeof(int));
            table.Columns.Add("Id", typeof(string));
            table.Columns.Add("Destination", typeof(string));
            table.Columns.Add("VisitorName", typeof(string));
            table.Columns.Add("ContactNumber", typeof(string));
            table.Columns.Add("Rating", typeof(int));
            table.Columns.Add("Tags", typeof(string));
            table.Columns.Add("Comment", typeof(string));
            table.Columns.Add("Submitted", typeof(DateTime));

            int ratingTotal = 0;
            foreach (BsonDocument document in documents)
            {
                int rating = document.GetValue("rating", 0).ToInt32();
                ratingTotal += rating;
                string[] tags = document.GetValue("tags", new BsonArray()).AsBsonArray
                    .Select(tag => tag.AsString)
                    .ToArray();
                DateTime submitted = document.Contains("submittedUtc")
                    ? document["submittedUtc"].AsBsonDateTime.ToUniversalTime()
                    : DateTime.MinValue;
                table.Rows.Add(
                    table.Rows.Count + 1,
                    document.GetValue("_id", BsonNull.Value).ToString(),
                    document.GetValue("destination", string.Empty).AsString,
                    document.GetValue("visitorName", string.Empty).AsString,
                    document.GetValue("contactNumber", string.Empty).AsString,
                    rating,
                    string.Join(", ", tags),
                    document.GetValue("comment", string.Empty).AsString,
                    submitted);
            }

            count = documents.Count;
            averageRating = count == 0 ? 0 : (double)ratingTotal / count;
            return table;
        }
    }
}
