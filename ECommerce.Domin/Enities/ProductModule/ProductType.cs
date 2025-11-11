using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Enities.ProductModule
{
    
    public class ProductType : BaseEnitity<int>
    {
        public string Name { get; set; } = null!;
    }
}
