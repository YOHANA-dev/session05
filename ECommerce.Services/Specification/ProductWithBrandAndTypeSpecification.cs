using ECommerce.Domin.Entities.ProductModule;
using ECommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specification
{
    public class ProductWithBrandAndTypeSpecification : BaseSpecification<Product ,int >
    {
        public ProductWithBrandAndTypeSpecification(ProductQueryParams queryParams)
                      : base(ProductSpecificationHelper.GetProductCriteria(queryParams))
        {
            AddInclude(P=> P.ProductBrands);
            AddInclude(P=> P.ProductTypes);

            switch(queryParams.Sort)
            {   
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;

                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;

            }

            ApplyPagination(queryParams.PageSize , queryParams.PageIndex);


        }



        public ProductWithBrandAndTypeSpecification(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductBrands);
            AddInclude(P => P.ProductTypes);
        }
    }
}
