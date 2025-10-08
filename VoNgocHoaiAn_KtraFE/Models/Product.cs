using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace VoNgocHoaiAn_KtraFE.Models
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<string> Images { get; set; }
        public List<string> Sizes { get; set; }
        public string Description { get; set; }
    }
}