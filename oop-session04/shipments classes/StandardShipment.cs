using oop_session04.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class StandardShipment:Shipment , ITrackable, IInsurable

    {
        public StandardShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress) : base(trackingcode, description, weight, deliveryfee, deliveryaddress)
        {

        }

        public override decimal EstimatedCost
        {

            get => deliveryfee + ((decimal)weight * 5) ;
        }

        public override string PrintShipment()
        {
            return $"Tracking Code: {trackingcode}\n" +
                   $"Description: {description}\n" +
                   $"Weight: {weight} kg\n" +
                   $"Delivery Fee: {deliveryfee:C}\n" +
                   $"Destination: {Destination.GetFullAddress()}\n" +
                   $"Estimated Cost: {EstimatedCost:C} \n";
                
        }
        public string GetTrackingStatus()
        {
            return $"Shipment with Tracking Code: {trackingcode} is in transit.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
