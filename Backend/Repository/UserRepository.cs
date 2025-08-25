using Domain;

namespace Repository
{
    public class UserRepository : IRepository<User>
    {
        

        private static List<User> _AllCustomers = new List<User>() { };
        private static List<User> _AllDeliveryPartners = new List<User>() { };
        private static List<User> _AllArtists = new List<User>()
        {
            new User(222, "Bob"),
            new User(333, "Shelby"),
            new User(666, "Kaaris"),
        };

        private static List<User> _AllUsers = new List<User>() { };//add all lists


        public IEnumerable<User> GetAll() => _AllUsers;

        public User GetById(int id) => _AllUsers.FirstOrDefault(u => u.Id == id);

        public void Add(User user) => _AllUsers.Add(user);


        public void Update(User user)
        {
            var existingArtist = GetById(user.Id);
            if (existingArtist != null)
            {
                existingArtist.Id = user.Id;
                existingArtist.Name = user.Name;
                
            }
        }
        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null) _AllUsers.Remove(user);
        }
    }
}
