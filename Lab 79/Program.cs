//File Name:Lab 79
//Author: Eng. Hana Hesham
//Version: 1
//purpose: a C# console application that tracks a bank balance.
//Date: 9\6

using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;

namespace Lab_79
{
    internal class Program
    {
        static void Deposit(ref double balance, double amount) 
        {
            if (amount >= 0)
            {
                balance += amount;
            }
            else
            {
                Console.WriteLine("Invalid input");
            }
                
        }

        static void Withdraw(ref double balance, double amount) 
        {
            if(amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient funds");
            }
        
        }
        static void Main(string[] args)
        {
            double balance = 1000;
            Withdraw(ref balance, 200);
            Console.WriteLine(balance);
            Deposit(ref balance, 500);
            Console.WriteLine(balance);
            Withdraw(ref balance, 1500);
            Console.WriteLine(balance);
        }
    }
}
