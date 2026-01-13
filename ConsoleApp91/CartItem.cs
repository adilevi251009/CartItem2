using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp91
{
    public class CartItem
    {
        private string productName;
        private int quantity;
        private double unitPrice;

        public CartItem(string productName, int quantity, double unitPrice)
        {
            this.productName = productName;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
        }

        public string GetProductName()
        {
            return productName;
        }
        public int GetQuantity()
        {
            return quantity;
        }
        public double GetUnitPrice()
        {
            return unitPrice;
        }
        public void SetQuantity(int quantity) 
        {
            this.quantity = quantity;
        }

        public void SetUnitPrice(double unitPrice)
        {
            this.unitPrice = unitPrice;
        }

        public void SetProductName(string productName)
        {
            this.productName = productName;
        }

        public CartItem(CartItem other)
        {
            this.productName = other.productName;
            this.quantity = other.quantity;
            this.unitPrice = other.unitPrice;
        }

        public double TotalPrice()
        {
            return this.quantity * this.unitPrice;
        }

        public override string ToString()
        {
            return $"Product: {this.productName}, Quantity: {this.quantity}, Unit Price: {this.unitPrice}";
        }
    }
}
