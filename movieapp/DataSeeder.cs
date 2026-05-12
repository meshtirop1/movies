namespace movieapp;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Only seed if no movies exist yet
        // Like: if not Movie.objects.exists() in Django
        if (db.Movies.Any()) return;

        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Inception",
                Genre = "Sci-Fi",
                Rating = 5,
                Year = 2010,
                Description = "A thief who steals corporate secrets through dream-sharing technology is given the task of planting an idea into a CEO's mind."
            },
            new Movie
            {
                Title = "The Dark Knight",
                Genre = "Action",
                Rating = 5,
                Year = 2008,
                Description = "Batman faces the Joker, a criminal mastermind who wants to plunge Gotham City into anarchy and chaos."
            },
            new Movie
            {
                Title = "Interstellar",
                Genre = "Sci-Fi",
                Rating = 5,
                Year = 2014,
                Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival."
            },
            new Movie
            {
                Title = "Parasite",
                Genre = "Thriller",
                Rating = 5,
                Year = 2019,
                Description = "A poor family schemes to become employed by a wealthy family by infiltrating their household."
            },
            new Movie
            {
                Title = "The Godfather",
                Genre = "Drama",
                Rating = 5,
                Year = 1972,
                Description = "The aging patriarch of an organized crime dynasty transfers control of his empire to his reluctant son."
            },
            new Movie
            {
                Title = "Pulp Fiction",
                Genre = "Crime",
                Rating = 4,
                Year = 1994,
                Description = "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in tales of violence and redemption."
            },
            new Movie
            {
                Title = "The Shawshank Redemption",
                Genre = "Drama",
                Rating = 5,
                Year = 1994,
                Description = "Two imprisoned men bond over years, finding solace and eventual redemption through acts of common decency."
            },
            new Movie
            {
                Title = "Forrest Gump",
                Genre = "Drama",
                Rating = 4,
                Year = 1994,
                Description = "The presidencies of Kennedy and Johnson, Vietnam, Watergate, and other events unfold through the eyes of an Alabama man."
            },
            new Movie
            {
                Title = "The Matrix",
                Genre = "Sci-Fi",
                Rating = 5,
                Year = 1999,
                Description = "A computer hacker learns about the true nature of reality and his role in the war against its controllers."
            },
            new Movie
            {
                Title = "Goodfellas",
                Genre = "Crime",
                Rating = 4,
                Year = 1990,
                Description = "The story of Henry Hill and his life in the mob, covering his rise and fall as a gangster in New York."
            }
        };

        db.Movies.AddRange(movies);
        db.SaveChanges();
    }
}