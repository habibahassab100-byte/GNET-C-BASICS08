using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Xml.Linq;

namespace GNET_C_BASICS08
{
    using System;

    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract class Shipment : ITrackable, IInsurable
    {
        public string TrackingCode { get; private set; }
        public string Description { get; set; }

        private decimal weight;

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");

                weight = value;
            }
        }

        public decimal DeliveryFee { get; private set; }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 0, new DeliveryAddress())
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero.");

            if (deliveryFee < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");

            DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight < 0)
                throw new ArgumentException("Packing weight cannot be negative.");

            Weight = newWeight + packingWeight;
        }

        protected void PrintBasicDetails(string shipmentType)
        {
            Console.WriteLine(shipmentType);
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description : " + Description);
            Console.WriteLine("Weight : " + Weight + " KG");
            Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination : " + Destination.GetFullAddress());
        }

        public abstract void PrintShipment();

        public abstract string GetTrackingStatus();

        public abstract decimal CalculateInsurance();
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("Standard Shipment");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
            Console.WriteLine("------------------------------------------");
        }
    }

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra fee cannot be negative.");

            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("Express Shipment");
            Console.WriteLine("Extra Fee : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
            Console.WriteLine("------------------------------------------");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination country cannot be empty.");

            if (customsFee < 0)
                throw new ArgumentException("Customs fee cannot be negative.");

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report for " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("International Shipment");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
            Console.WriteLine("------------------------------------------");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report for " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("Completed Shipment");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
            Console.WriteLine("------------------------------------------");
        }
    }

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        public Driver Driver { get; set; }

        private Shipment[] shipments;
        private int shipmentCount;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            shipmentCount = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipmentCount)
                    throw new IndexOutOfRangeException();

                return shipments[index];
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            if (shipmentCount >= shipments.Length)
                throw new InvalidOperationException("Delivery center is full.");

            shipments[shipmentCount] = shipment;
            shipmentCount++;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipmentCount - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipmentCount - 1] = null;
                    shipmentCount--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================");

            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                ITrackable trackable = shipments[i];
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            shipment.PrintShipment();
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            Console.WriteLine("Insurance Cost : " + shipment.CalculateInsurance() + " EGP");
        }
    }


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
            #region Practical
            Driver driver = new Driver(
            1,
            "Ahmed Mohamed",
            "01012345678"
        );

            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.Driver = driver;

            DeliveryAddress address1 = new DeliveryAddress(
                "Cairo",
                "Nasr City",
                10
            );

            DeliveryAddress address2 = new DeliveryAddress(
                "Cairo",
                "Heliopolis",
                20
            );

            DeliveryAddress address3 = new DeliveryAddress(
                "Berlin",
                "Main Street",
                15
            );

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                address1
            );

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                address2,
                30
            );

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                address3,
                "Germany",
                100
            );

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            Console.WriteLine(
                "Standard Shipment Insurance : " +
                standard.CalculateInsurance().ToString("F2") +
                " EGP"
            );

            Console.WriteLine(
                "Express Shipment Insurance : " +
                express.CalculateInsurance().ToString("F2") +
                " EGP"
            );

            Console.WriteLine(
                "International Shipment Insurance : " +
                international.CalculateInsurance().ToString("F2") +
                " EGP"
            );

            Console.WriteLine("==========================================");

            ITrackable[] trackableShipments =
            {
            standard,
            express,
            international
        };

            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            Console.WriteLine("==========================================");

            IInsurable[] insurableShipments =
            {
            standard,
            express,
            international
        };

            foreach (IInsurable shipment in insurableShipments)
            {
                DeliveryReport.PrintInsurance(shipment);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Helper");
            Console.WriteLine("==========================================");

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Update Weight");
            Console.WriteLine("==========================================");

            Console.WriteLine("Original Weight : " + standard.Weight + " KG");

            standard.UpdateWeight(5);

            Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

            standard.UpdateWeight(standard.Weight, 0.5m);

            Console.WriteLine(
                "Weight After Packing : " + standard.Weight + " KG"
            );

            Shipment[] shipments =
            {
            standard,
            express,
            international
        };

            Console.WriteLine("==========================================");
            Console.WriteLine("Shipment Array");
            Console.WriteLine("==========================================");

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }

            CompletedShipment completed = new CompletedShipment(
                "SH004",
                "Documents",
                1,
                40,
                address1
            );

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005",
                "Priority Package",
                4,
                100,
                address3,
                "Germany",
                50
            );

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion
        }
    }
}
