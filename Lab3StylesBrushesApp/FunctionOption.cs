using System;

namespace Lab3StylesBrushesApp
{
    public class FunctionOption
    {
        public string Name { get; set; } = "";
        public Func<double, double, double, double> Formula { get; set; } = (x, y, z) => 0;

        public override string ToString()
        {
            return Name;
        }
    }
}