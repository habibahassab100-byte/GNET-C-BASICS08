using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Xml.Linq;

namespace GNET_C_BASICS08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question one 
            // What is Abstraction in Object - Oriented Programming?
            //Abstraction is an OOP concept that hides unnecessary implementation details and
            //shows only the essential features of an object.It allows users to focus on what an object does rather than how it works internall
            // Why is abstraction considered one of the four pillars of OOP?
            //Abstraction is one of the four pillars of OOP because it reduces complexity,
            //improves code organization, and makes software easier to maintain and extend. It also helps hide implementation details and exposes only the necessary functionalit
            #endregion
            #region Question two
            //A)What is the difference between an Abstract Class and an Interface ?
            //An Abstract Class can contain abstract methods, implemented methods, fields, and constructors.
            // An Interface defines a contract that classes must implement.It mainly contains method and property declarations.
            // A class inherits from an abstract class using :, while it implements an interface using
            //B)When would you choose an Interface instead of an Abstract Class?
            //An Interface is preferred when different classes need to share the same behavior contract but do not necessarily belong to the same inheritance hierarchy.
            //It also allows a class to implement multiple interface
            //C) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //No, it does not allow a class to inherit from multiple classes, including abstract classes.
            //Yes, a class can implement multiple interfaces, allowing it to support multiple contract
            #endregion

        }
    }
}
