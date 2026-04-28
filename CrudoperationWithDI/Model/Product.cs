namespace CrudoperationWithDI.Model
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }

}


//Single Responsibility Principle (SRP):
// The Product class has a single responsibility, which is to represent the properties of a product. It does not contain any business logic or methods that perform operations on the product data. This adheres to the Single Responsibility Principle, as the class is focused solely on representing the product's attributes.



// a class have single responsibility and single reason to change, which is to represent the properties of a product. It does not contain any business logic or methods that perform operations on the product data. This adheres to the Single Responsibility Principle, as the class is focused solely on representing the product's attributes.