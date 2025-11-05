using System;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class Customer:IEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public override string ToString()
        {
            return $"Id:{Id}Name:{FullName},Price: {Email}";
        }
    }
}
