using System;

class Program
{
    static void Main(string[] args)
    {
        Product candyCanes = new Product("Candy Canes", 5378, 1.50, 10);
        Order order1 = new
        (
            [
                candyCanes, 
                new Product("Magic Reindeer", 1225, 10000, 12), 
                new Product("Hot Chocolate", 1776, 0.75, 755)
            ],
            new Customer
            (
                "Santa Claus", 
                new Address
                (
                    "527 N. CandyCane Ln.", 
                    "Santa's Workshop", 
                    "North Pole", 
                    "Antarctica"
                )
            )
        );

        Order order2 = new
        (
            [
                new Product("Atomic Habits", 3421, 24.99, 1), 
                candyCanes, 
                new Product("Lemon Bread", 2967, 9.99, 5)
            ],
            new Customer
            (
                "Spencer Christiansen", 
                new Address
                (
                    "142 S 2nd E",
                    "Rexburg",
                    "Idaho",
                    "USA"
                )
            )
        );

        order1.Display();
        order2.Display();
    }
}