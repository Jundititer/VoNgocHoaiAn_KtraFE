using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VoNgocHoaiAn_KtraFE.Models;


namespace VoNgocHoaiAn_KtraFE.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult Detail()
        {
            var product = new Product
            {
                Name = "Áo Tay Lửng Nữ V-neck",
                Price = 199000,
                Description = "Áo kiểu nữ tay 3/4 cổ V, chất liệu mềm mịn thoáng mát.",
                Images = new List<string>
                {
                    "/Content/images/img1.jpg",
                    "/Content/images/img2.jpg",
                    "/Content/images/img3.jpg"
                },
                Sizes = new List<string> { "S", "M", "L", "XL" }
            };

            return View(product);
        }
    }
}