using BankS.Services;

namespace BankS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var service = new CardTypeService();
       /*     var message = service.Update(2, "debit");
            Console.WriteLine(message);*/
           /* var getAll = service.GetAll(1, 5);
            Console.WriteLine(getAll);
            foreach (var item in getAll)
            {
                Console.WriteLine($"{item.Id} - {item.Name}");
            }*/

            /* var getDataById = service.GetCardById(10);
             Console.WriteLine($"{getDataById.Id} - {getDataById.Name}");*/

            var servic = new CardService();
            //servic.Create("1234567887654321", 300, 3, 2020, 1);

            
        }
    }
}
