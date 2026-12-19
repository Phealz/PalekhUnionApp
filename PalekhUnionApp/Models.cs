using System;

namespace PalekhUnionApp
{
    public class User
    {
        public int UserId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Login { get; set; }
        public string RoleName { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Manufacturer { get; set; }
        public string CategoryName { get; set; }
        public string SubcategoryName { get; set; }
        public string Composition { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public string StockText => TotalQuantity > 5 ? "много" : "мало";
    }

    public class ProductItem
    {
        public int ProductItemId { get; set; }
        public int ProductId { get; set; }
        public int SizeId { get; set; }
        public string SizeValue { get; set; }
        public string SizeType { get; set; }
        public int Quantity { get; set; }

        public override string ToString() => $"{SizeValue} ({SizeType}) — в наличии: {Quantity} шт.";
    }

    public class Client
    {
        public int ClientId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public override string ToString() => FullName;
    }

    public class CartItem
    {
        public int ProductItemId { get; set; }
        public string ProductName { get; set; }
        public string SizeValue { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Sum => UnitPrice * Quantity;
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public decimal TotalSum { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductItemId { get; set; }
        public string ProductName { get; set; }
        public string Manufacturer { get; set; }
        public string SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Sum => UnitPrice * Quantity;
    }
}
