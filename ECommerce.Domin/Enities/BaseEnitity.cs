using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Enities
{
    public class BaseEnitity<TKey>
    {
        public TKey Id { get; set; } = default!;

        // GUID ID => string, ...
    }
}
