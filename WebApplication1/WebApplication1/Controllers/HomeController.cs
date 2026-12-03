using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Leonard()
        {
            var leonardBiodata = new Biodata
            {
                    LastName = "Futol",
                    FirstName = "Leonard",
                    MiddleName = "Fungo",
                    University = "PUP - Sta. Mesa",
                    StudentNumber = "2024-01101-MN-0",
                    Degree = "BS Computer Science",
                    BirthDate = "04-14-2006",
                    Age = "20",
                    Sex = 'M',
                    Street = "15 Ruben Jr. St., Richland 1 Subd.",
                    Barangay = "Brgy. Sauyo",
                    City = "Quezon City",
                    Province = "Metro Manila",
                    Region = "NCR",
                    ZipCode = "1116",
                    ContactNumber = "+639944308226",
                    EmailAddress = "leonard.futol.14@gmail.com",
                    CivilStatus = "Single",
                    Nationality = "Filipino",
                    Religion = "Catholic",
                    Height = "170cm",
                    Weight = "65kg",
                    BloodType = "N/A",
                    HairColor = "Black",
                    EyeColor = "Brown",
                    FavoriteColor = "Blue",
            };

            return View(leonardBiodata);
        }

        public IActionResult Kent()
        {
            var KentID = new CardViewModel
            {
                LastName = "ESCOREL",
                FirstName = "KENT ANDREW",
                Address = new Address
                {
                    AddressLine1 = "BLK 6 Lot 1 Fercon St. Ext.",
                    AddressLine2 = "",
                    Barangay = "Tandang Sora",
                    City = "Quezon City",
                    Region = "NCR",
                    PostalCode = "1116",
                    Country = "Philippines"
                },
                Sex = Sex.Male,
                Skills = new List<string> { "Java", "Spring Boot" },
                DateOfBirth = new DateOnly(2006, 1, 18),
                Email = "kentescorel@gmail.com",
                CardNumber = "2024-01105-M-0",
                School = "PUP - Sta. Mesa",
                Program = "BS Computer Science",
                CivilStatus = "Single",
                Phone = "0932-249-3619",
                PictureUrl = "/wwwroot/images/card/ID_Pic.jpg",
                ProjectQRUrl = "/wwwroot/images/card/CollabWiseQR.png"
            };
            return View(KentID);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
