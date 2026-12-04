using System.Text;
using System.Threading.Channels;
using TechService.data;

namespace TechService
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var context = new TechServiceDbContext();
            historyLenovo(context);
        }


        public static void WriteAllDevices(TechServiceDbContext context)
        {
            var result = context.Customers.Select(x => new
            {
                CustomerName = x.Name,
                Devices = x.Devices.Select(d => new
                {
                    d.Model,
                    d.Brand,
                })
            }).ToList();

            foreach (var customer in result)
            {
                Console.WriteLine($"Customer: {customer.CustomerName}");
                foreach (var device in customer.Devices)
                {
                    Console.WriteLine($"  Device: {device.Brand} {device.Model}");
                }
            }
        }
        public static void WriteAllProblems(TechServiceDbContext context)
        {
            var result = context.RepairOrders.Where(r => r.IsCompleted == false).Select(x => new
            {
                x.DeviceId,
                x.CreatedOn,
                x.ReportedProblem
            }).ToList();

            foreach (var repairOrder in result)
            {
                var device = context.Devices.FirstOrDefault(d => d.Id == repairOrder.DeviceId);
                var customer = context.Customers.FirstOrDefault(c => c.Id == device.CustomerId);

                Console.WriteLine($"Customer: {customer.Name}, Device: {device.Brand} {device.Model}, Reported Problem: {repairOrder.ReportedProblem}, Created On: {repairOrder.CreatedOn}");
            }

        }


        public static void TotalRevenue(TechServiceDbContext context)
        {
            var totalRevenue = context.RepairTasks.Sum(x => x.Price);
            Console.WriteLine($"Total Revenue: {totalRevenue}");
        }

        public static void historyLenovo(TechServiceDbContext context)
        {
            var result = context.RepairOrders
                .Where(ro => ro.Device.Brand == "Lenovo" 
                    && ro.Device.Model == "ThinkPad T480" 
                    && ro.Device.SerialNumber == "LT480-001")
                .Select(ro => new
                {
                    ro.Device.Model,
                    ro.ReportedProblem
                }).ToList();

            foreach (var device in result)
            {
                Console.WriteLine(device);
            }
        }     
    }  
}
