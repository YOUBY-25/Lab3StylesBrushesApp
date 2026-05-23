using System.Collections.Generic;

namespace Lab3StylesBrushesApp
{
    public static class Logic
    {
        public static List<FunctionOption> GetOptions()
        {
            return new List<FunctionOption>
            {
                new FunctionOption
                {
                    Name = "Null option",
                    Formula = (x, y, z) => 0
                },

                new FunctionOption
                {
                    Name = "Sum: X + Y + Z",
                    Formula = (x, y, z) => x + y + z
                },

                new FunctionOption
                {
                    Name = "Product: X * Y * Z",
                    Formula = (x, y, z) => x * y * z
                }
            };
        }
    }
}