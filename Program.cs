using ClassesHomework.models;

Movie movie = new Movie();
movie.Title = "The Dark Knight";
movie.Length = 152;
movie.Description = "When the menace known as the Joker wreaks havoc...";
movie.Director = "Christopher Nolan";

Console.WriteLine(
    $"TITLE->:{movie.Title}\nDESCRIPTION->:{movie.Description}\nLENGTH->:{movie.Length}\nDIRECTOR->:{movie.Director}");

Console.WriteLine("----------------------------------------------------------------------");

Food food = new Food
{
    Name = "Pizza",
    Price = 20.50m,
    Ingredients = new[] { "cheese", "tomato", "Pepperoni" }
};

Console.WriteLine(
    $"FOOD NAME->: {food.Name}\nFOOD PRICE->: {food.Price}\nFOOD INGREDIENTS->: [{string.Join(", ", food.Ingredients)}]");

Console.WriteLine("---------------------------------------------------------------------");

Book book = new Book
{
    Title = "1984",
    Author = "George Orwell",
    Genre = "Dystopian Fiction",
    PageCount = 328
};

Console.WriteLine($"BOOK -> {book.Title}\nAUTHOR -> {book.Author}\nPAGES -> {book.PageCount}\nGENRE -> {book.Genre}");