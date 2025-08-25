/* Objects/Domain <-->  Repository/DataAccess Layer <--> Services/Business Layer <--> Controller/Presentation Layer */
///*------------*/                       

//Entity Layer : All my objects
                    
namespace Domain
{
    public class Product
    {
        public int Id { get; set; }//TODO: automatic, Guid id?
        public string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; }
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }//TODO: image url? Like inside my project or Web

        public int ArtisanID { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        public int Stock { get; set; } = 1;


        
        public Product
            (
            int id, 
            string title, 
            string category, 
            int artisanID, 
            decimal price,  
            bool isAvailable, 
            int stock,
            string imageUrl
            )

        {
            this.Id = id;
            this.Title = title;
            this.Category = category;
            this.ArtisanID = artisanID;
            this.Price = price;
            this.IsAvailable = isAvailable;
            this.Stock = stock;
            this.ImageUrl = imageUrl;
        }

    }
}
