using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace lab_4
{
    public class Computer
    {
        public string CPU { get; set; }
        public string GPU { get; set; }
        public int RAM { get; set; }
        public List<string> OtherComponents { get; set; } = new List<string>();

        public void Display(string title)
        {
            Console.WriteLine($"--- {title} ---");
            Console.WriteLine($"Процессор: {CPU}");
            Console.WriteLine($"ОЗУ: {RAM} ГБ");
            Console.WriteLine($"Видеокарта: {GPU}");
            Console.WriteLine($"Доп. компоненты: {(OtherComponents.Count > 0 ? string.Join(", ", OtherComponents) : "нет")}");
            Console.WriteLine(new string('-', 30));
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            Computer clone = (Computer)this.MemberwiseClone();
            clone.OtherComponents = new List<string>(this.OtherComponents);
            return clone;
        }
    }
}
