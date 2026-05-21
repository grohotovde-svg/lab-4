using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4
{
    public interface IComputerFactory
    {
        Computer Construct();
    }

    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct() => new ComputerBuilder()
            .WithCPU("Intel Core i3")
            .WithRAM(8)
            .WithGPU("Integrated")
            .WithComponent("Wi-Fi Card")
            .Build();
    }

    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct() => new ComputerBuilder()
            .WithCPU("Intel Core i9-13900K")
            .WithRAM(32)
            .WithGPU("NVIDIA RTX 4090")
            .WithComponent("Liquid Cooling")
            .WithComponent("RGB Lighting")
            .Build();
    }

    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct() => new ComputerBuilder()
            .WithCPU("AMD Ryzen 5")
            .WithRAM(16)
            .WithGPU("RTX 3060")
            .Build();
    }
}
