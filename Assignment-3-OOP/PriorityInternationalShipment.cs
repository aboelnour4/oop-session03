using System;

namespace Assignment_01_OOP_C50
{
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
            Console.WriteLine(" Priority Customs Report ");

            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine("Priority Shipment");
        }

        public override void PrintShipment()
        {
            Console.WriteLine(" Priority International Shipment");
            base.PrintShipment();
        }
    }
}