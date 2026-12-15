using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress) : base(trackingcode, description, weight, deliveryfee, deliveryaddress)
        {
          
        }
        public override decimal EstimatedCost =>deliveryfee + ((decimal)weight * 5);

        public override string PrintShipment()
        {
            return $"Tracking Code: {trackingcode}\n" +
                   $"Description: {description}\n" +
                   $"Weight: {weight} kg\n" +
                   $"Delivery Fee: {deliveryfee:C}\n" +
                   $"Destination: {Destination.GetFullAddress()}\n" +
                   $"Estimated Cost: {EstimatedCost:C}";
        }
    }
    }
