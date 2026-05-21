namespace lab_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== 1. Работа со Строителем ===");
            var customPC = new ComputerBuilder()
                .WithCPU("M2 Ultra")
                .WithRAM(64)
                .WithGPU("Apple GPU")
                .WithComponent("Thunderbolt Hub")
                .Build();
            customPC.Display("Кастомный ПК");

            Console.WriteLine("\n=== 2. Демонстрация Клонирования (Prototype) ===");
            Computer original = new GamingComputerFactory().Construct();

            Computer shallowClone = original.ShallowCopy();
            Computer deepClone = original.DeepCopy();

            shallowClone.OtherComponents.Add("MODIFIED_SHALLOW");
            deepClone.OtherComponents.Add("MODIFIED_DEEP");

            Console.WriteLine("Оригинал после модификации клонов:");
            original.Display("Original PC");

            Console.WriteLine("\n=== 3. Демонстрация Singleton Registry ===");
            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;

            Console.WriteLine($"registry1 == registry2: {ReferenceEquals(registry1, registry2)}");

            Computer gamingProto = registry1.GetPrototype("gaming");
            gamingProto.CPU = "AMD Threadripper"; 
            gamingProto.Display("Измененный прототип из реестра");

            Computer gamingProtoFresh = registry1.GetPrototype("gaming");
            gamingProtoFresh.Display("Повторный запрос того же прототипа");

            Console.ReadKey();
        }
    }
}
