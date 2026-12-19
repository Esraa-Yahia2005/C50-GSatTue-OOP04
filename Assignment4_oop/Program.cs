using System.Diagnostics.Contracts;

namespace Assignment4_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1


            //Q1 Abstraction
            //a) What is Abstraction in Object - Oriented Programming?
            //Abstraction means hiding unnecessary details and showing only the important features of an object

            //b) Why is abstraction considered one of the four pillars of OOP?
            //Because it makes the code simpler, easier to understand, and hides complex implementation details.

            //Q2 Abstract Classes vs.Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //An Abstract Class can have abstract and normal methods, and constructors.
            //An Interface defines a contract that a class must follow.


            //b) When would you choose an Interface instead of an Abstract Class?
            //When different classes need to share the same behavior but don't need to share a common parent class.

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //No, a class cannot inherit from multiple abstract classes in C#.
            //Yes, a class can implement multiple interfaces
            #endregion
    }
    }
}
