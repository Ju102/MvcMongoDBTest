using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver.Search;

namespace MvcMongoDBTest.Models
{
    [BsonIgnoreExtraElements]
    public class Movie
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; } = null!;

        [BsonElement("plot")]
        public string Plot { get; set; } = null!;

        [BsonElement("genres")]
        public string[]? Genres { get; set; }

        [BsonElement("year")]
        public int Year { get; set; }

        [BsonElement("rated")]
        public string? Rated { get; set; }

        [BsonElement("imdb")]
        public Imdb? Imdb { get; set; }

        [BsonElement("plot_embedding")]
        public float[]? PlotEmbedding { get; set; }

        [BsonElement("score")]
        public double Score { get; set; }

        [BsonElement("scoreDetails")]
        [BsonIgnoreIfNull]
        public SearchScoreDetails? ScoreDetails { get; set; }

        [BsonElement("paginationToken")]
        public string? PaginationToken { get; set; }
    }
}