using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared
{
    public class PaginatedResult<TEntity>
    {
        // علشان اعمل Pagination لازم اعرف الصفحة اللي انا فيها و حجم الصفحة و عدد العناصر الكلي و البيانات اللي هعرضهاو لازم اعمل Constructor عشان ابعتلها القيم دي
        public PaginatedResult(int pageIndex, int pageSize, int count, IEnumerable<TEntity> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            Data = data;
        }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count { get; set; }
        public IEnumerable<TEntity> Data { get; set; }
  
    }
}
