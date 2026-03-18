using System;
using System.Collections.Generic;
using System.Text;

namespace RPGInventory
{
    internal class Item
    {
        public int Quantity { get; set; }
        public string Name { get; set; } = "";
        public float Value { get; set; }
        public Item(string name, int quantity,float value)
        {
            this.Name = name;
            this.Quantity = quantity;
            this.Value = value;
        }
    }
}
