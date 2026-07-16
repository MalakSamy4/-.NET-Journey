using System.ComponentModel;

namespace ATM_SYSTEM
{
    internal class Program
    {
        enum ATMoperation
        {
            Check_balance = 1,
            Withdrawl = 2,
            Deposite = 3,
            ChangePassword=4,
            EXIT=5  
        }
        static int balance = 1000;
       static string password = "1234";
        static void Main(string[] args)
        {
            Login();
            char choice;
            do
            {
                choice = UserOperationAgain();

            } while (choice == 'Y' || choice == 'y');
            Console.WriteLine("Thank you for using our ATM. Goodbye!");
            Environment.Exit(0);
        }
        static void ChangePassword()
        {
            string currentPassword;
            string newPassword;
            int attempts = 2;

            Console.Write("Enter Current Password: ");
            currentPassword = Console.ReadLine();

            if (currentPassword != password)
            {
                do
                {
                    Console.WriteLine($"Incorrect current password. You have {attempts} attempt(s) remaining.");
                    currentPassword = Console.ReadLine();
                    attempts--;

                } while (currentPassword != password && attempts > 0);
            }

            if (currentPassword == password)
            {
                Console.Write("Enter New Password: ");
                newPassword = Console.ReadLine();

                password = newPassword;

                Console.WriteLine("Your password has been changed successfully.");
            }
            else
            {
                Console.WriteLine("Too many incorrect attempts.");
                Console.WriteLine("Password change has been cancelled.");
            }
        }
        static void Withdrawal()
        {
            int amount = 0;
            Console.WriteLine("Enter amount to withdral:");
            amount = int.Parse(Console.ReadLine());
            if(amount>balance )
            {
                Console.WriteLine("Insufficient Balance");
            }
            else if(amount <= 0)
            {
                Console.WriteLine("Invalid Amount");
            }
            else
            {
                balance -= amount;
                Console.WriteLine("Withdrawal Successful.");
                Console.WriteLine($"Current Balance :{balance} EGP");
            }
        }
        static void Deposit()
        {
            Console.WriteLine("Enter amount to deposite:");
            int amount = int.Parse(Console.ReadLine());
            if (amount> 0)
            {
                Console.WriteLine("Deposit Successful.");
               balance += amount ;
                Console.WriteLine($"Current Balance :{balance} EGP");
            }
            else
            {
                Console.WriteLine("Invalid Amount");
            }
            
        } 
        static void Check_Balance()
        {            
            Console.WriteLine($" Your Balance Is {balance}");
                       
        }
       static  char UserOperationAgain()
        {
            char operationagain='N';
            ATMoperation newoperation = UserOperation();

            if(newoperation!= ATMoperation.EXIT)
            {
                Console.WriteLine("Do You Want To Do New Operation Again  [Y/N] ?");

                operationagain = char.Parse(Console.ReadLine());
            }
            return operationagain;
        }
        static ATMoperation UserOperation()
        {
            
            int operationNumber = UserChoice();
            ATMoperation operation = (ATMoperation)operationNumber;
               if (operation == ATMoperation.Check_balance)
                {
                    Check_Balance();
                }
                else if (operation == ATMoperation.Deposite)
                {
                   Deposit();
                }
                else if (operation == ATMoperation.Withdrawl)
                {
                    Withdrawal();
                }
                else if (operation == ATMoperation.ChangePassword)
                {
                ChangePassword();
                }
                else if (operation == ATMoperation.EXIT)
                {
                    Console.WriteLine("Thank you for using our ATM. Goodbye!");
                    Environment.Exit(0);
                }
            return operation;

        }

         static int UserChoice()
        {
            WelcomeMessage();
            int user_choice;
            bool isValid;

            do
            {
                Console.Write("Please Enter The Number Of Operation You Want (1:5): ");

                isValid = int.TryParse(Console.ReadLine(), out user_choice);

                if (!isValid)
                {
                    Console.WriteLine("Please enter numbers only.");
                }
                else if (user_choice < 1 || user_choice > 5)
                {
                    Console.WriteLine("Please enter a number between 1 and 5.");
                }

            } while (!isValid || user_choice < 1 || user_choice > 5);

            return user_choice;
        }
        static void WelcomeMessage()
        {
           
            Console.WriteLine("-----------------------------");

            Console.WriteLine("        Welcome to ATM     ");

            Console.WriteLine("-----------------------------");

            Console.WriteLine("1. Check_balance");

            Console.WriteLine("2. Withdrawl");

            Console.WriteLine("3. Deposite");

            Console.WriteLine("4. ChangePin");

            Console.WriteLine("5. EXIT");
               

        }
          static void Login()
        {           
           string userpassword;
            int trypass = 2;
            Console.WriteLine("Please Enter Your Password:");
            userpassword = Console.ReadLine();
            if (userpassword != password)
            {
                do
                {
                    Console.WriteLine("Wrong Password");
                    Console.WriteLine($"You only have {trypass} attempts.");
                    Console.WriteLine($"enter correct password");
                    userpassword =Console.ReadLine();
                    trypass--;
                } while (trypass >0 && userpassword != password);
               if (trypass==0&& userpassword != password)
                {
                    Console.WriteLine("Your card has been blocked.");
                    Environment.Exit(0);
                }
                                  
            }
           
        } 
    }
}
