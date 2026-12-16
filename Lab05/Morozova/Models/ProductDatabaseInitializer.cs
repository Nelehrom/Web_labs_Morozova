using System.Data.Entity;

namespace Morozova.Models
{
    public class ProductDatabaseInitializer : DropCreateDatabaseIfModelChanges<ProductContext>
    {
        protected override void Seed(ProductContext context)
        {
            var cars = new Category { CategoryName = "Машины" };
            var planes = new Category { CategoryName = "Самолеты" };
            var trucks = new Category { CategoryName = "Грузовики" };
            var ships = new Category { CategoryName = "Корабли" };
            var rockets = new Category { CategoryName = "Ракеты" };
            var newArrivals = new Category { CategoryName = "Новинки" };
            context.Categories.AddRange(new[] { cars, planes, trucks, ships, rockets, newArrivals });

            context.Products.AddRange(new[]
            {
                new Product
                {
                    ProductName = "Convertible Car",
                    Description = "This convertible car is fast! The engine is powered by a neutrino based battery (not included). Power it up and let it go!",
                    ImagePath = "carconvert.png", UnitPrice = 22.50, Category = cars
                },
                new Product
                {
                    ProductName = "Old-time Car",
                    Description = "There's nothing old about this toy car, except it's looks. Compatible with other old toy cars.",
                    ImagePath = "carearly.png", UnitPrice = 15.95, Category = cars
                },
                new Product
                {
                    ProductName = "Fast Car",
                    Description = "Yes this car is fast, but it also floats in water.",
                    ImagePath = "carfast.png", UnitPrice = 32.99, Category = cars
                },
                new Product
                {
                    ProductName = "Super Fast Car",
                    Description = "Use this super fast car to entertain guests. Lights and doors work!",
                    ImagePath = "carfaster.png", UnitPrice = 8.95, Category = cars
                },
                new Product
                {
                    ProductName = "Old Style Racer",
                    Description = "This old style racer can fly (with user assistance). Gravity controls flight duration. No batteries required.",
                    ImagePath = "carracer.png", UnitPrice = 34.95, Category = cars
                },
                new Product
                {
                    ProductName = "Ace Plane",
                    Description = "Authentic airplane toy. Features realistic color and details.",
                    ImagePath = "planeace.png", UnitPrice = 95.00, Category = planes
                },
                new Product
                {
                    ProductName = "Glider",
                    Description = "This fun glider is made from real balsa wood. Some assembly required.",
                    ImagePath = "planeglider.png", UnitPrice = 4.95, Category = planes
                },
                new Product
                {
                    ProductName = "Paper Plane",
                    Description = "This paper plane is like no other paper plane. Some folding required.",
                    ImagePath = "planepaper.png", UnitPrice = 2.95, Category = planes
                },
                new Product
                {
                    ProductName = "Propeller Plane",
                    Description = "Rubber band powered plane features two wheels.",
                    ImagePath = "planeprop.png", UnitPrice = 32.95, Category = planes
                },
                new Product
                {
                    ProductName = "Early Truck",
                    Description = "This toy truck has a real gas powered engine. Requires regular tune ups.",
                    ImagePath = "truckearly.png", UnitPrice = 15.00, Category = trucks
                },
                new Product
                {
                    ProductName = "Fire Truck",
                    Description = "You will have endless fun with this one quarter sized fire truck.",
                    ImagePath = "truckfire.png", UnitPrice = 26.00, Category = trucks
                },
                new Product
                {
                    ProductName = "Big Truck",
                    Description = "This fun toy truck can be used to tow other trucks that are not as big.",
                    ImagePath = "truckbig.png", UnitPrice = 29.00, Category = trucks
                },
                new Product
                {
                    ProductName = "Big Ship",
                    Description = "Is it a boat or a ship. Let this floating vehicle decide by using its artifically intelligent computer brain!",
                    ImagePath = "boatbig.png", UnitPrice = 95.00, Category = ships
                },
                new Product
                {
                    ProductName = "Paper Boat",
                    Description = "Floating fun for all! This toy boat can be assembled in seconds. Floats for minutes! Some folding required.",
                    ImagePath = "boatpaper.png", UnitPrice = 4.95, Category = ships
                },
                new Product
                {
                    ProductName = "Sail Boat",
                    Description = "Put this fun toy sail boat in the water and let it go!",
                    ImagePath = "boatsail.png", UnitPrice = 42.95, Category = ships
                },
                new Product
                {
                    ProductName = "Rocket",
                    Description = "This fun rocket will travel up to a height of 200 feet.",
                    ImagePath = "rocket.png", UnitPrice = 122.95, Category = rockets
                }
            });
        }
    }
}
