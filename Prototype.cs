using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        public static PrototypeRegistry Instance => _instance.Value;

        private Dictionary<string, Computer> _prototypes = new Dictionary<string, Computer>();

        private PrototypeRegistry()
        {
            _prototypes["office"] = new OfficeComputerFactory().Construct();
            _prototypes["gaming"] = new GamingComputerFactory().Construct();
            _prototypes["home"] = new HomeComputerFactory().Construct();
        }

        public Computer GetPrototype(string key)
        {
            if (_prototypes.ContainsKey(key))
            {
                return _prototypes[key].DeepCopy();
            }
            throw new Exception("Прототип не найден");
        }
    }
}
