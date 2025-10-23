using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClassesAndObject
{
    class Bicycle
    {
        public string Color { get; set; } 
    
        
        public string Size { get; set; }
    
    public string Type { get; set; }

public string YearModel { get; set; }
    
    public string Name { get; set; }
        public int Id { get; set; }

        
        public void DisplayProperties() {
            Console.WriteLine($"Bicycle brand: {Name}");
            Console.WriteLine($"Bicycle color: {Color}");
            Console.WriteLine($"Bicycle size: {Size}");
            Console.WriteLine($"Bicycle year model: {YearModel}");
            Console.WriteLine($"Bicycle Id: {Id}");
            Console.WriteLine($"Bicycle type: {Type}");
        }
        
        
        
        public void Forward()
        {
            Console.WriteLine($"Bicycle {Name} {Color} {YearModel} is moving forward");
        
        }
public void Backward()
        {
            Console.WriteLine($"Bicycle {Name} {Color} {YearModel} is moving backward");

        }

    }
}
