using System;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class Order:IEntity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public double Quantity { get; set; }
        public override string ToString()
        {
            return $"Id:{Id}CustomerId:{CustomerId},ProductId: {ProductId},Quantity: {Quantity}";
        }
    }
}
