using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Exceptions
{
    //// C# 12 Feature : Abstract Class can be used as EXCEPTION
    //// You can not Create Instance from Abstract Class
    //// You can Inherit from Abstract Class
    //// You can Throw Abstract Class as EXCEPTION
    //// You can Catch Abstract Class as EXCEPTION
    //// This is Useful when you have Multiple Exception Types that share common behavior or properties
    //// and you want to group them under a single base exception type for easier handling.
    //// Example : NotFoundException as Abstract Class and ProductNotFoundException , BasketNotFoundException as Derived Classes
    //// This allows you to catch all NotFoundExceptions in a single catch block if needed.
    //// It also promotes code reusability and cleaner exception handling logic.
    //// Example Usage:

    /// <summary>
    ///  C# 12 ==> primary CTOR
    /// </summary>
    public abstract class NotFoundException(string message)  : Exception(message)
    {

    }

    public class ProductNotFoundException(int id) : NotFoundException ($"Product with Id {id} not found.")
    {
     
    }

    public class BasketNotFoundException(string id)  : NotFoundException ($"Basket with Id {id} not found.")
    {
    }
}
