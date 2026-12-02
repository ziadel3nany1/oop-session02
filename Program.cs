using System;

namespace oopsession02
{
    public struct DeliveryAddress
    {
        private string City;
        private string Street;
        private int BuildingNumber;
        public DeliveryAddress(string city, string street, int bnumber)
        {
            City = city;
            Street = street;
            BuildingNumber = bnumber;
        }
        public string GetfullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    public class Shipment
    {
        private string trackingCode;
        private string description;
        protected double weight;
        protected decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }

        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + ((decimal)weight*5);
            }
        }
        public Shipment(string tcode)
        {
            if (!string.IsNullOrWhiteSpace(tcode))
                trackingCode = tcode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }
        public Shipment(string tcode, string descrip, double w, decimal dfee, DeliveryAddress dest)
        {
            if (!string.IsNullOrWhiteSpace(tcode))
                trackingCode = tcode;
            if (!string.IsNullOrWhiteSpace(descrip))
                description = descrip;
            if (w > 0)
                weight = w;
            if (dfee > 0)
                deliveryFee = dfee;
            if (dest.GetfullAddress() != null)
                Destination = dest;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }
        public void PrintShipmentDetails()
        {
            Console.WriteLine($"Tracking Code  :{trackingCode}");
            Console.WriteLine($"Description    :{description}");
            Console.WriteLine($"Weight         :{weight} kg");
            Console.WriteLine($"Delivery Fee   :{deliveryFee} EGP");
            Console.WriteLine($"Estimated Cost :{EstimatedCost} EGP");
            Console.WriteLine($"Destination    :{Destination.GetfullAddress()}");
        }
    }
    public class StandardShipment : Shipment
    {
        public StandardShipment(string tcode) : base(tcode)
        {
        }
        public StandardShipment(string tcode, string descrip, double w, decimal dfee, DeliveryAddress dest) : base(tcode, descrip, w, dfee, dest)
        {
        }
    }
    class ExpressShipment : Shipment
    {
        private decimal extraFee ;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                    extraFee = value;
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + ((decimal)weight*5) + extraFee;
            }
        }
        public void PrintShipmentDetails()
        {
            base.PrintShipmentDetails();
            Console.WriteLine($"Extra Fee      :{extraFee} EGP");
        }
        public ExpressShipment(string tcode) : base(tcode)
        {
            extraFee = 20;
        }
        public ExpressShipment(string tcode, string descrip, double w, decimal dfee, DeliveryAddress dest, decimal efee) : base(tcode, descrip, w, dfee, dest)
        {
            if (efee > 0)
                extraFee = efee;
        }
    }
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string  DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + ((decimal)weight*5) + customsFee;
            }
        }
        public void PrintShipmentDetails()
        {
            base.PrintShipmentDetails();
            Console.WriteLine($"Destination Country :{destinationCountry}");
            Console.WriteLine($"Customs Fee         :{customsFee} EGP");
        }
        public InternationalShipment(string tcode) : base(tcode)
        {
            destinationCountry = "Unknown";
            customsFee = 0;
        }
        public InternationalShipment(string tcode, string descrip, double w, decimal dfee, DeliveryAddress dest, string dcountry, decimal cfee) : base(tcode, descrip, w, dfee, dest)
        {
            if (!string.IsNullOrWhiteSpace(dcountry))
                destinationCountry = dcountry;
            if (cfee > 0)
                customsFee = cfee;
        }
    }
    public class DelivaryCenter
    {
        private string centerName;
        private Shipment[] shipments;
        private string type;
        public string Type { get; set; }
        public DelivaryCenter(int size ,string name )
        {
            shipments = new Shipment[size];
            centerName = name;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >=0 && index <shipments.Length)
                    return shipments[index];
                return default(Shipment);
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this[string tcode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == tcode)
                        return shipments[i];
                }
                return null;
            }

        }
        public bool RemoveShipment(string tcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == tcode)
                {
                    shipments[i] =null;
                    return true;
                }
            }
            return false;
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("================================================");
            Console.WriteLine($"Delivary Center: {centerName}");
            Console.WriteLine("================================================\n");
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"{type} Shipment: ");
                    shipments[i].PrintShipmentDetails();
                    Console.WriteLine("\n--------------------\n");

                }
            }
        }
        public void PrintRemainingShipments()
        {

            Console.WriteLine("\n================================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("================================================");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"Tracking Code : {shipments[i].TrackingCode}");
                    Console.WriteLine("...");
                    Console.WriteLine();
                }
            }
        }

    }
    class Program
    {
        public static void ReadShipments(int num, DelivaryCenter center)
        {

            string trackingCode, description, city, street , destinationCountry;
            double w;
            decimal dfee , customsFee;
            int bnumber, choice;
            bool isValid = true;

            for (int i = 0; i < num; i++)
            {

                do
                {
                    Console.WriteLine("1. Standard Shipment");
                    Console.WriteLine("2. Express Shipment");
                    Console.WriteLine("3. International Shipment");
                    Console.Write("Choose Shipment Type: ");
                    isValid = int.TryParse(Console.ReadLine(), out choice);
                } while (choice <= 0 && !isValid);
                
                Console.WriteLine($"Enter Shipment {i+1} Data");
                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(trackingCode));
                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(description));
                do
                {
                    Console.Write("Weight: ");
                    isValid = double.TryParse(Console.ReadLine(), out w);
                } while (w <= 0 && !isValid);
                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out dfee);
                } while (dfee <= 0 && !isValid);
                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(city));
                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(street));
                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out bnumber);
                } while (bnumber <= 0 && !isValid);

                DeliveryAddress dest = new DeliveryAddress(city, street, bnumber);
                switch (choice)
                {
                    case 1:
                        StandardShipment shipment = new StandardShipment(trackingCode, description, w, dfee, dest);
                        center.Type = "Standard";
                        if (center.AddShipment(shipment) == false)
                        {
                            Console.WriteLine("Failed to add shipment. The delivery center is full.");
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("================================================");
                            Console.WriteLine($"Shipment {i+1} added successfully.");
                            Console.WriteLine("================================================\n");
                        }
                        break;
                    case 2:
                        ExpressShipment expressShipment = new ExpressShipment(trackingCode, description, w, dfee, dest, 20);
                        center.Type = "Express";

                        if (center.AddShipment(expressShipment) == false)
                        {
                            Console.WriteLine("Failed to add shipment. The delivery center is full.");
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("================================================");
                            Console.WriteLine($"Shipment {i+1} added successfully.");
                            Console.WriteLine("================================================\n");
                        }
                        break;
                    case 3:
                        do
                        {
                            Console.Write("Destination Country: ");
                            destinationCountry = Console.ReadLine();
                        } while (string.IsNullOrWhiteSpace(destinationCountry));
                        do
                        {
                            Console.Write("Customs Fee: ");
                            isValid = decimal.TryParse(Console.ReadLine(), out customsFee);
                        } while (customsFee <= 0 && !isValid);
                        InternationalShipment internationalShipment = new InternationalShipment(trackingCode, description, w, dfee, dest, destinationCountry, customsFee);
                        center.Type = "International";
                        if (center.AddShipment(internationalShipment) == false)
                        {
                            Console.WriteLine("Failed to add shipment. The delivery center is full.");
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("================================================");
                            Console.WriteLine($"Shipment {i+1} added successfully.");
                            Console.WriteLine("================================================\n");
                        }
                        break;
                }
                
                
            }
        }
        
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

            #region Practical Question
            string name;
            do
            {
                Console.Write("Enter Delivary Center Name: ");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Delivary Center Name cannot be empty. Please try again.");
                }
            } while (string.IsNullOrWhiteSpace(name));
            DelivaryCenter center = new DelivaryCenter(20, name);
            ReadShipments(1,center);
            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("\nShipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }

            
            center.PrintRemainingShipments();

            #endregion

        }
    }

}