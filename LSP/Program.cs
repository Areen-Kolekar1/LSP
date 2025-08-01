namespace LSP
{
    internal class Program
    {
        static void Main(string[] args)
        {
       
            Car car = new Car { Name = "Swift" };
            Scooter scooter = new Scooter { Name = "Activa" };
            Bus bus = new Bus { Name = "Volvo" };

          
            DriveService service = new DriveService();

         
            service.StartDriving(car);     
            service.StartDriving(scooter); 
            service.StartDriving(bus);     
        }
    }
}
