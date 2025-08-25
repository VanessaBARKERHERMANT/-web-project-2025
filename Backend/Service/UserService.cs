
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain;
using Repository;

namespace Service
{
    public class UserService : IService<User>
    {
        private readonly IRepository<User> _repository;

        public UserService(IRepository<User> repository)
        {
            _repository = repository;
        }

        public IEnumerable<User> GetAll() => _repository.GetAll();

        public User GetById(int id) => _repository.GetById(id);

        public void Add(User artist)
        {
            ValidateUser(artist, isNew: true);
            _repository.Add(artist);
        }

        public void Update(User artist)
        {
            ValidateUser(artist, isNew: false);
            _repository.Update(artist);
        }

        public void Delete(int id) => _repository.Delete(id);

        private void ValidateUser(User user, bool isNew)
        {
            // Name Validation
            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentException("Product title cannot be null, empty, or whitespace.");
            if (user.Name.Length < 3)
                throw new ArgumentException("Product title must be at least 3 characters long.");
            if (user.Name.Length > 50)
                throw new ArgumentException("Product title cannot exceed 20 characters.");

            // Email Validation
            

            //Password Validation

            // Unique ID Validation (for new courses only)
            if (isNew && _repository.GetAll().Any(c => c.Id == user.Id))
                throw new ArgumentException($"A product with ID {user.Id} already exists.");
        }
    }
}
