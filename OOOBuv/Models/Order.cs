using System;
using System.Collections.Generic;

namespace OOOBuv.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string PickupPoint { get; set; }
        public string ClientFullName { get; set; }
        public string PickupCode { get; set; }
        public string Status { get; set; }
        public List<OrderDetail> Details { get; set; } = new List<OrderDetail>();
        public decimal TotalPrice { get; set; }
    }

    public class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductArticle { get; set; }
        public int Quantity { get; set; }
        public Product Product { get; set; }
    }
}