using System;
using System.Collections.Generic;
using System.Text;

namespace Shopping_List.Models
{
    public class ShopModel
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }

        public ShopModel(string name) => ShopName = name;
    }
}
