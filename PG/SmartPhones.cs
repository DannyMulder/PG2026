namespace PG
{
    public class SmartPhones(int id, string brand, string model, float size, float price, int stock)
    {
        public int Id { get; set; } = id;
        public string Brand { get; set; } = brand;
        public string Model { get; set; } = model;
        public float Size { get; set; } = size;
        public float Price { get; set; } = price;
        public int Stock { get; set; } = stock;
    }
}
