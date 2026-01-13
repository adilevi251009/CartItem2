using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp91
{
    public class ShoppingCart
    {
        private CartItem[] itemArr = new CartItem[100];
        private int itemCount;

        public ShoppingCart()
        {
            this.itemCount = 0;
        }

        public double Average()
        {
            double sum = 0;
            for (int i = 0; i < this.itemCount; i++)
            {
                sum += this.itemArr[i].TotalPrice();
            }
            return sum / itemCount;
        }

        public CartItem[] TotalCart()
        {
            double avg = this.Average();
            CartItem[] resultArr = new CartItem[this.itemCount];
            int resultCount = 0;
            for (int i = 0; i < this.itemCount; i++)
            {
                if (this.itemArr[i].TotalPrice() > avg)
                {
                    resultArr[resultCount] = this.itemArr[i];
                    resultCount++;
                }
            }
            CartItem[] finalArr = new CartItem[resultCount];
            for (int i = 0; i < resultCount; i++)
            {
                finalArr[i] = resultArr[i];
            }
            return finalArr;
        }

        public CartItem[] TotalCart2() //פתרון נוסף 
        {
            double avg = this.Average();
            CartItem[] itemsAboveAvg = new CartItem[this.itemCount];
            int idx = 0;
            for (int i = 0; i < this.itemCount; i++)
            {
                if (this.itemArr[i].TotalPrice() > avg)
                {
                    itemsAboveAvg[idx] = this.itemArr[i];
                    //itemsAboveAvg[idx] = new CartItem(this.itemArr[i]);
                    idx++;
                }
            }
            return itemsAboveAvg;
        }

        public CartItem FindByName(CartItem productName)
        {
            for (int i = 0; i < this.itemCount; i++)
            {
                if (this.itemArr[i].GetProductName() == productName.GetProductName())
                {
                    return this.itemArr[i];
                }
            }
            return null;
        }

        public bool Insert(CartItem cartItem)
        {
            for (int i = 0; i < this.itemCount; i++)
            {
                if (this.itemArr[i].GetProductName() == cartItem.GetProductName())
                {
                    int newQuantity = this.itemArr[i].GetQuantity() + cartItem.GetQuantity();
                    this.itemArr[i].SetQuantity(newQuantity);
                    return true;
                }
            }
            if (this.itemCount < 100)
            {
                this.itemArr[this.itemCount] = new CartItem(cartItem);
                this.itemCount++;
                return true;
            }
            return false;
        }


        public bool Insert2(CartItem cartItem)
        {
            if (this.itemCount == 100)
            {
                return false;
            }
            if (FindByName(cartItem) == null)
            {
                this.itemArr[this.itemCount] = new CartItem(cartItem);
                this.itemCount++;
                return true;
            }
            else
            {
                CartItem existingItem = FindByName(cartItem);
                int newQuantity = existingItem.GetQuantity() + cartItem.GetQuantity();
                existingItem.SetQuantity(newQuantity);
                return true;
            }
        }

        public bool Insert3(CartItem cartItem) //תוכנית נוספת - של איריס 
        {
            if (this.itemCount == 100)
            {
                return false;
            }
            CartItem cartFound= FindByName(cartItem);
            if (FindByName(cartItem) == null)
            {
                this.itemArr[this.itemCount] = cartItem;
                this.itemCount++;
            }
            else
            {
                cartFound.SetQuantity(cartItem.GetQuantity()+cartItem.GetQuantity());
            }
            return true;
        }
    }
}
