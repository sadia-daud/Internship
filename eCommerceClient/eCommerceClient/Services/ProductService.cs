using eCommerceClient.Model;

namespace EcommerceClient.Services
{
    public class ProductService
    {
        public List<Product> GetProducts()
        {
            return new List<Product>()
            {
                new Product
                {
                    Id = 1,
                    Name = "iPhone 12",
                    Price = 998,
                    Brand = "Apple",
                    Rating = 5,
                    ImageUrl = "images/iphone.png",
                    Description = "Latest smartphone"
                },

                new Product
                {
                    Id = 2,
                    Name = "GoPro Hero",
                    Price = 998,
                    Brand = "GoPro",
                    Rating = 4,
                    ImageUrl = "images/gopro.png",
                    Description = "Action Camera"
                }
            };
        }
    }
}
