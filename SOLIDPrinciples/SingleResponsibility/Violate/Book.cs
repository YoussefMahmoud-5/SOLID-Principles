namespace SOLIDPrinciples.SingleResponsibility.Violate
{
    internal class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Author { get; set; } = null!;
        public decimal Price { get; set; }
        public int Year { get; set; }

        public Book(int id, string name, string author, decimal price, int year)
        {
            Id = id;
            Name = name;
            Author = author;
            Price = price;
            Year = year;
        }


    }
}
