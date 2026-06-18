namespace DataAccess.Entities
{
    public class Personel
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string NationalCode { get; set; }

        public ICollection<Role> role { get; set; }

        public Address Address { get; set; }
    }
}
