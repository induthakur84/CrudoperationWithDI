using CrudoperationWithDI.Model;

namespace CrudoperationWithDI.Services.IServices
{
    public interface IProductService
    {
      IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        //Product GetProductByname(string name);
    }
}

// how to depency injection in c#?



// SOLID Principles in C#:
// Open/Closed Principle (OCP):
// this interface is open for extension but closed for. We can add new methods to the IProductService interface without modifying the existing code that uses it. This allows us to extend the functionality of our application without breaking existing code.
















// what is interface in C#?
// a interface in c# we are just declaring the method signature
// but we are not providing the implementation of the method.
// It is a contract that defines a set of methods that a class must implement
// . An interface can contain only method signatures, properties, events, and indexers
// . It cannot contain any implementation code. A class that implements an interface must provide an implementation for all the members defined in the interface. Interfaces are used to achieve abstraction and to define a common set of behaviors that can be implemented by different classes.

//What is abstraction in programming?

// we can achieve the abstraction with the help of interface



//Open/Closed Principle (OCP):



//how to achiveve multiple inheritance in c#?
//In C#, multiple inheritance is not supported for classes, 