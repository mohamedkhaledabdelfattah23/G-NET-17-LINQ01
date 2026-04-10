
using LINQ_01.DataSources;
namespace LINQ_01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 01
            //Question 01:

            //var product = Sources.ProductList.Where(p => p.Category == "Seafood").Select(p => new {p.ProductName , p.UnitPrice});

            //foreach(var pro in product)
            //{
            //    Console.WriteLine(pro);
            //}





            //Question 02:


            //var productName = Sources.ProductList.Select(p => p.ProductName).ToList();
            //foreach(var name in productName)
            //{
            //    Console.WriteLine(name);
            //}






            //Question 03:


            //var result = Sources.ProductList.OrderBy(p => p.UnitPrice).Select(p => new { p.ProductName, p.UnitPrice });

            //foreach (var product in result)
            //{
            //    Console.WriteLine(product);
            //}






            //Question 04:


            //var result = Sources.ProductList.Where(p => p.UnitPrice > 10 && p.UnitPrice < 30);

            //foreach (var product in result)
            //{
            //    Console.WriteLine(product);
            //}





            //Question 05:

            //var result = Sources.ProductList.Where(p => p.Category == "Condiments" && p.UnitsInStock > 0);

            //foreach (var product in result)
            //{
            //    Console.WriteLine(product);
            //}




            //Question 06:


            //var product = Sources.ProductList.Select(p => new { Name = p.ProductName, Price = p.UnitPrice, StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock" });

            //foreach(var pro in product)
            //{
            //    Console.WriteLine(pro);
            //}





            //Question 07:



            //var indexPoduct = Sources.ProductList.Select((p, i) => new { Position = i + 1, p.ProductName });


            //foreach (var pro in indexPoduct)
            //{
            //    Console.WriteLine($"{pro.Position}.{pro.ProductName}");
            //}





            //Question 08:

            //var sortedProducts = Sources.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);


            //foreach (var pro in sortedProducts)
            //{
            //    Console.WriteLine(pro);
            //}



            //Question 09:



            //var beverages = Sources.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);

            //foreach (var pro in beverages)
            //{
            //    Console.WriteLine($"Name: {pro.ProductName}, Stock: {pro.UnitsInStock}");
            //}






            //Question 10:



            //var orders = from c in Sources.CustomerList
            //                   from o in c.Orders
            //                   where o.OrderDate.Year >= 1997
            //                   select new { c.CustomerID, o.OrderDate };


            //foreach(var o in orders)
            //{
            //    Console.WriteLine(o);
            //}





            //Question 11:

            //var indexPoduct = Sources.ProductList.Select((p, i) => new { Position = i + 1, p.ProductName });


            //foreach (var pro in indexPoduct)
            //{
            //    Console.WriteLine($"{pro.Position}.{pro.ProductName}");
            //}




            //Question 12:


            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);




            //Question 13:




            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();

            //foreach (var pro in result)
            //{
            //    Console.WriteLine(pro);
            //} 
            #endregion






        }
    }
}
