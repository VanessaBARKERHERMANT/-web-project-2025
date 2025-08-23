/* Objects/Domain <-->  Repository/DataAccess Layer <--> Services/Business Layer <--> Controller/Presentation Layer */
///*------------*/                       

//Entity Layer : All my objects

using System.Security.Cryptography;

///*------------*/                       
namespace Domain
{
    public class Product
    {
        public int _id { get; set; }
        public string _title { get; set; }
        public string _description { get; set; }
        public string _category { get; set; }       
        public string _imageUrl { get; set; }//TODO: image url?

        public int _artistId { get; set; }
        public DateTime _dateCreated { get; set; } = DateTime.UtcNow;//TODO: change date

        public decimal _price { get; set; }
        public bool _isAvailable { get; set; } = true;
        public int _stock { get; set; } = 1;

        public Product(_id _title_description_category_imageUrl_artistId_dateCreated_price_isAvailable_stock)
        {
            
        }

    }
}
