using InheritanceAndService.ClassCore;

namespace InheritanceAndServiceClass.AppService
{
    public class CarServices : ICarServices
    {
        public void GetData()
        {
            Console.WriteLine("CarServices");
        }
    }
}
