/* Objects/Domain <-->  Repository/DataAccess Layer <--> Services/Business Layer <--> Controller/Presentation Layer */
//                     /*-------------------------*/                       

// Data Access Layer: Data storage and retrieval

using Domain;
using System.ComponentModel;

namespace Repository
{
    public class ProductRepository : IRepository<Product>
    {
        public static List<String> AllCategories = new List<string>()
        {
            "Painting", "Jewelry", "Pottery", "Sculpture", "Textile", "Wood"
        };

        //id, title, category, artisanID, price, isAvailable, stock, imageURL
        private static List<Product> _AllProducts = new List<Product>()
        {
            new Product (1, "Standing Bird",         "Painting",  222, 50,   true, 5, "Domaine/Images/Products/1.jpg"),
            new Product (2, "Sunset Over Mountains", "Painting",  222, 785,  false,5, "Domaine/Images/Products/2.jpg"),
            new Product (3, "Glass Flower Vase",     "Pottery",   333, 1,    true, 2, "Domaine/Images/Products/3.jpg"),
            new Product (4, "Wooden Dining Chair",   "Wood",      333, 42,   true, 6, "Domaine/Images/Products/4.jpg"),
            new Product (5, "Christmas sweater",     "Textile",   666, 43,   true, 2, "Domaine/Images/Products/5.jpg"),
            new Product (6, "Coffee Mug",            "Pottery",   666, 6666, false,6, "Domaine/Images/Products/6.jpg"),
            new Product (7, "Spongebob's Head",      "Sculpture", 222, 66,   true, 2, "Domaine/Images/Products/7.jpg"),
            new Product (8, "Cutting Board",         "Wood",      666, 3,    true, 2, "Domaine/Images/Products/8.jpg"),
            new Product (9, "Sea at night",          "Painting",  333, 78,   false,2, "Domaine/Images/Products/9.jpg"),
            new Product(10, "Diamond Necklace",      "Jewelry",   222, 90,   true, 7, "Domaine/Images/Products/10.jpg"),
        };

        public IEnumerable<Product> GetAll() => _AllProducts;

        public Product GetById(int id) => _AllProducts.FirstOrDefault(p => p.Id == id);

        public void Add(Product product) => _AllProducts.Add(product);


        public void Update(Product product)
        {
            var existingProduct = GetById(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Id = product.Id;
                existingProduct.Title = product.Title;
                existingProduct.Category = product.Category;
                existingProduct.ArtisanID = product.ArtisanID;
                existingProduct.Price = product.Price;
                existingProduct.IsAvailable = product.IsAvailable;
                existingProduct.Stock = product.Stock;
                existingProduct.ImageUrl = product.ImageUrl;
            }
        }
        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null) _AllProducts.Remove(product);
        }

    }
    
}