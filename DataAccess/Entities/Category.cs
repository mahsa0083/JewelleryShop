namespace DataAccess.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string CategorySub { get; set; }

        public int IsActive { get; set; }
        public ICollection<Product>Products { get; set; }
    }
}