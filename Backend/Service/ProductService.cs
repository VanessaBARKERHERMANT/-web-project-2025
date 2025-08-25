/* Objects/Domain <-->  Repository/DataAccess Layer <--> Services/Business Layer <--> Controller/Presentation Layer */
//                                                     /*------------------------*/                       

//Business Layer : Core logic

using Domain;
using Repository;

namespace Service
{
    public class ProductService : IService<Product>
    {
        private readonly IRepository<Product> _repository;

        public ProductService(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAll() => _repository.GetAll();

        public Product GetById(int id) => _repository.GetById(id);

        public void Add(Product product)
        {
            ValidateProduct(product, isNew: true);
            _repository.Add(product);
        }

        public void Update(Product product)
        {
            ValidateProduct(product, isNew: false);
            _repository.Update(product);
        }

        public void Delete(int id) => _repository.Delete(id);

        private void ValidateProduct(Product product, bool isNew)
        {
            // Name Validation
            if (string.IsNullOrWhiteSpace(product.Title))
                throw new ArgumentException("Product title cannot be null, empty, or whitespace.");
            if (product.Title.Length < 3)
                throw new ArgumentException("Product title must be at least 3 characters long.");
            if (product.Title.Length > 50)
                throw new ArgumentException("Product title cannot exceed 50 characters.");

            // Description Validation
            if (product.Description.Length > 200)
                throw new ArgumentException("Product description cannot exceed 200 characters.");

            // Unique ID Validation (for new courses only)
            if (isNew && _repository.GetAll().Any(c => c.Id == product.Id))
                throw new ArgumentException($"A product with ID {product.Id} already exists.");
        }
    }
}
