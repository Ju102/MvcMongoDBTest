using MongoDB.Driver;
using MvcMongoDBTest.Models;

namespace MvcMongoDBTest.Repositories
{
    public class RepositoryMovies
    {
        private readonly IMongoCollection<Movie> _moviesCollection;

        public RepositoryMovies(IConfiguration config)
        {
            var connectionString = config.GetSection("MongoDbSettings:ConnectionString").Value;
            var databaseName = config.GetSection("MongoDbSettings:DatabaseName").Value;
            var collectionName = config.GetSection("MongoDbSettings:CollectionName").Value;

            // Se inicia el cliente y la colección
            var mongoClient = new MongoClient(connectionString);
            var mongoDatabase = mongoClient.GetDatabase(databaseName);
            _moviesCollection = mongoDatabase.GetCollection<Movie>(collectionName);
        }

        public async Task<List<Movie>> GetMoviesAsync(int limit = 50)
        {
            return await _moviesCollection
                .Find(_ => true)
                .Limit(limit)
                .ToListAsync();
        }

        public async Task<(List<Movie>, long TotalResults)> SearchMoviesAsync(string? search, int currentPage, int resultsNumber)
        {
            var builder = Builders<Movie>.Filter;
            var filter = builder.Empty;

            // Si el usuario busca algo, se crea un filtro de búsqueda (ignora mayúsculas/minúsculas)
            if (!string.IsNullOrWhiteSpace(search))
            {
                filter = builder.Regex(m => m.Title, new MongoDB.Bson.BsonRegularExpression(search, "i"));
            }

            var totalResults = await _moviesCollection.CountDocumentsAsync(filter);

            var movies = await _moviesCollection
                .Find(filter)
                .Skip((currentPage - 1) * resultsNumber)
                .Limit(resultsNumber)
                .ToListAsync();

            return (movies, totalResults);
        }

        public async Task<Movie?> GetMovieByIdAsync(string id)
        {
            return await _moviesCollection
                .Find(m => m.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task CreateMovieAsync(Movie newMovie)
        {
            await _moviesCollection.InsertOneAsync(newMovie);
        }

        public async Task UpdateMovieAsync(string id, Movie updatedMovie)
        {
            updatedMovie.Id = id;

            // ReplaceOneAsync reemplaza el documento completo que coincida con el Id
            await _moviesCollection.ReplaceOneAsync(m => m.Id == id, updatedMovie);
        }

        public async Task DeleteMovieAsync(string id)
        {
            await _moviesCollection.DeleteOneAsync(m => m.Id == id);
        }


    }
}
