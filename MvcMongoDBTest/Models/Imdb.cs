using MongoDB.Bson.Serialization.Attributes;

namespace MvcMongoDBTest.Models
{
    [BsonIgnoreExtraElements]
    public class Imdb
    {
        [BsonElement("rating")]
        public double Rating { get; set; }

        [BsonElement("votes")]
        public int Votes { get; set; }

        [BsonElement("id")]
        public int Id { get; set; }
    }
}