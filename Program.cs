namespace oopsession02
{
    public class Shipment 
    {
        public string TrackCode { get; set; }
    }
    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }
    }
    class Program
    {
        static void Main()
        {
            #region Theoretical Questions

            #region Question 1 (a)
            // a.What is the difference between a class and a struct?
            // A class is a reference type, it is stored on the heap and accessed through a reference,classes can have inheritance and polymorphism
            // a struct is a value type, stored on the stack and accessed directly, cannothave inheritance and polymorphism

            #endregion

            #region Question 1 (b)
            // b.Why are classes more suitable than structs for large applications?
            // Classes are more suitable for large applications because they support inheritance and polymorphism,
            // which allows for code reuse and flexibility.
            #endregion

            #region Question 2 (a)
            // a.Which class is the parent class? Shipment is the parent class
            #endregion

            #region Question 2 (b)
            // b. Which class is the child class?  ExpressShipment is the child class
            #endregion

            #region Question 2 (c)
            // c.What members are inherited by ExpressShipment? TrackCode is inherited by ExpressShipment
            #endregion
            #region Question 2 (d)
            // d.Why is inheritance better than duplicating the same code in multiple classes?
            // because it promotes code reusability and maintainability.

            #endregion
            #endregion

        }
    }

}