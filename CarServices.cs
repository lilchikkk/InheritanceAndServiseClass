using InheritanceAndService.ClassCore;

namespace InheritanceAndServiceClass.AppService
{
    public class CarServices : ICarServices
    {
        public void GetData()
        {
            Console.WriteLine("CarServices");
        }

        public void PostData()
        {
            Console.WriteLine("Andmed on edukalt salvestatud");
        }

        public void PutData()
        {
            Console.WriteLine("Andmed on edukalt uuendatud");
        }

        public void DeleteData()
        {
            Console.WriteLine("Andmed on edukalt kustutatud");
        }
    }
}
