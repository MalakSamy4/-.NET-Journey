using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace Restaurant_Ordering_System
{
    internal class Program
    {
        enum useroptions
        {
            pizza = 1,
            burger = 2,
            pasta = 3,
            softdrink = 4,
            exit =5
        }
      
        static int pizzaprice = 120;
        static int burgerprice = 90;
        static int softdrink = 25;
        static int pastaprice = 150;
        static int subtotal = 0;

        static void Main(string[] args)
        {
            WelcomeMessage();
            
            orderagain();
            ConfirmOrder();

        }
        static void WelcomeMessage()
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("      Welcome To Our Restaurant       ");
            Console.WriteLine("--------------------------------------");
        }
        static void ShowMenue()
        {
            Console.WriteLine("1. Pizza      - 120 EGP");
            Console.WriteLine("2. Burger     - 90 EGP");
            Console.WriteLine("3. Pasta      - 150 EGP");
            Console.WriteLine("4. Soft Drink - 25 EGP");
            Console.WriteLine("5.Exit");
            Console.WriteLine("--------------------------------------");

        }

        static int UserChoice()
        {
            int choice;
            bool isvalid;
            do
            {
                Console.WriteLine("Please enter the number of your choice :");
                isvalid = int.TryParse(Console.ReadLine(), out choice);
                if (!isvalid)
                {
                    Console.WriteLine("\"Please enter numbers only\" ");
                }
                else if (choice > 5 || choice < 1)
                {
                    Console.WriteLine("please enter numbers between 1 & 6 :");
                }
            } while (!isvalid || choice >5 || choice < 1);
            return choice;
        }
        static int Quantity()
        {
            int quantity;
          
                Console.WriteLine("Enter Quantity:");
                bool isvalid = int.TryParse(Console.ReadLine(), out quantity);
                while (!isvalid)
                {
                Console.WriteLine("Please Enter Only Integar Number :");
                isvalid = int.TryParse(Console.ReadLine(), out quantity);
            }
           
            return quantity;

        }
        static useroptions UserOrder()
        {

            int itemquantity ;
            useroptions option = (useroptions)UserChoice();
            if (option == useroptions.pizza)
            {
                 itemquantity = Quantity();
                Console.WriteLine($"Quantity price of your order is: {itemquantity * pizzaprice}");
                subtotal += itemquantity * pizzaprice;
            }
            else if (option == useroptions.burger)
            {
                 itemquantity = Quantity();
                Console.WriteLine($"Quantity price of your order is: {itemquantity * burgerprice}");
                subtotal += itemquantity * burgerprice;
            }
            else if (option == useroptions.pasta)
            {
                 itemquantity = Quantity();
                Console.WriteLine($"Quantity price of your order is: {itemquantity * pastaprice}");
                subtotal += itemquantity * pastaprice;
            }
            else if (option == useroptions.softdrink)
            {
                itemquantity = Quantity();
                Console.WriteLine($"Quantity price of your order is: {itemquantity * softdrink}");
                subtotal += itemquantity * softdrink;
            }
           
            else
            {
                Console.WriteLine("Thank you for your visiting . goodbye ");
                Environment.Exit(0);
            }
            return option;

        }
        static void Checkout()
        {
            double tax = 0.14 * subtotal;
            double Service_Charge = 0.10 * subtotal;

            Console.WriteLine("===========Bill==========");
            Console.WriteLine($"Subtotal : {subtotal} ");
            Console.WriteLine($"Tax : {tax} ");
            Console.WriteLine($"Service_Charge : {Service_Charge}");
            Console.WriteLine("=========================");
            Console.WriteLine($"Total : {subtotal + tax + Service_Charge}");
        }
        static void orderagain()
        {
            string orderagain;
            useroptions UserOption;
           
            do
            {
                ShowMenue();
                UserOption= UserOrder();
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Do you want to order another item? (Y/N)");
                orderagain = Console.ReadLine();
                orderagain = orderagain.ToLower();
                Console.WriteLine("--------------------------------------");
            } while ( orderagain == "yes" || orderagain == "y");
            Checkout();

        }
        static void ConfirmOrder()
        {
            string confirmorder;
            Console.WriteLine("--------------------------------------");
            if (subtotal != 0)
            {
                do
                {
                    Console.WriteLine("Confirm Order?");
                    Console.WriteLine("yes");
                    Console.WriteLine("cancel");
                    confirmorder = Console.ReadLine();
                    confirmorder = confirmorder.ToLower();
                } while (confirmorder != "yes" && confirmorder != "cancel");
                if (confirmorder == "yes")
                {
                    Console.WriteLine("Order Placed Successfully");
                    Console.WriteLine("Thank You For Visiting Us.");
                }
                else
                {
                    Console.WriteLine("Order Cancelled.");
                }
            }
        }

    }
}
