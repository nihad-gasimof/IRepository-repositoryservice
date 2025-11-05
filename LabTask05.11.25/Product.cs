using System;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class Product : IEntity
    {
        public int Id { get; set ; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public override string ToString()
        {
            return $"Id:{Id }Name:{Name},Price: {Price}";
        }
    }
}
