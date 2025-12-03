using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.BasketModule
{
    public class CustomerBasket
    {
        public string Id { get; set; } = default!;
        public ICollection<BasketItem> Items { get; set; } = [];

        //   public string Id { get; set; } = default!; // انا كاتب كده string علشان ال Id بتاع ال Basket هيكون جاي من ال User Id يعنى مش هيكون auto incremented ده بتاع ال فرونت هو الى هي حطه و انا كده كده هخليه int بس اما اراجل يشترى الى جوه ال Basket هيبقى auto incremented

    }
}
