using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.DTOS.BasketDTOs
{
    public record BasketDTO(string Id , ICollection<BasketItemDTO> items); 
    //{
    //    // record ==>    مينفعش حد يعدل عليه يعنى محدش هيعرف يعدل على ال Object بتاعه بعد Create
    //    //public string Id { get; set; } = default!;
    //    //public ICollection<BasketItemDTO> Items { get; set; } = [];
    //}
}
