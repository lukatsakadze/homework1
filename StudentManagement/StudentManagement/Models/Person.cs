namespace StudentManagement.Models
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        protected Person(int id, string firstName, string lastName, string email)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }

        public string FullName => $"{FirstName} {LastName}";

        public override string ToString()
        {
            return $"[ID: {Id}] {FullName} ({Email})";
        }
    }
}
