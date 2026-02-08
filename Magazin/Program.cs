using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main(string[] args)
    {
        Order order = new Order();
        order.AddItem("ноутбук", 50000, 1);
        order.AddItem("мышь", 1000, 2);
        DiscountCalculator discountCalculator = new DiscountCalculator();
        discountCalculator.AddDiscount(new PercentageDiscount(10));
        IPayment payment = new CreditCardPayment();
        IDelivery delivery = new CourierDelivery();
        INotification notification = new EmailNotification();
        OrderProcessor orderProcessor = new OrderProcessor(payment, delivery, notification, discountCalculator);
        orderProcessor.ProcessOrder(order);
    }
}
public class Order
{
    private List<OrderItem> items = new List<OrderItem>();
    public void AddItem(string productName, double price, int quantity)
    {
        items.Add(new OrderItem { productName = productName, price = price, quantity = quantity });
    }
    public double GetTotalAmount()
    {
        return items.Sum(item => item.price * item.quantity);
    }
    public List<OrderItem> GetItems()
    {
        return items;
    }
}
public class OrderItem
{
    public string productName { get; set; } = string.Empty;
    public double price { get; set; }
    public int quantity { get; set; }
}
public interface IPayment
{
    void ProcessPayment(double amount);
}
public class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"оплата картой: {amount} тг");
    }
}
public class PayPalPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"оплата через paypal: {amount} тг");
    }
}
public class BankTransferPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"банковский перевод: {amount} тг");
    }
}
public interface IDelivery
{
    void DeliverOrder(Order order);
}
public class CourierDelivery : IDelivery
{
    public void DeliverOrder(Order order)
    {
        Console.WriteLine("доставка курьером");
    }
}
public class PostDelivery : IDelivery
{
    public void DeliverOrder(Order order)
    {
        Console.WriteLine("доставка почтой");
    }
}
public class PickUpPointDelivery : IDelivery
{
    public void DeliverOrder(Order order)
    {
        Console.WriteLine("самовывоз из пункта выдачи");
    }
}
public interface INotification
{
    void SendNotification(string message);
}
public class EmailNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"email уведомление: {message}");
    }
}
public class SmsNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"sms уведомление: {message}");
    }
}
public interface IDiscount
{
    double ApplyDiscount(double amount);
}
public class PercentageDiscount : IDiscount
{
    private double percentage;
    public PercentageDiscount(double percentage)
    {
        this.percentage = percentage;
    }
    public double ApplyDiscount(double amount)
    {
        return amount - (amount * percentage / 100);
    }
}
public class FixedAmountDiscount : IDiscount
{
    private double discountAmount;

    public FixedAmountDiscount(double discountAmount)
    {
        this.discountAmount = discountAmount;
    }

    public double ApplyDiscount(double amount)
    {
        return amount - discountAmount;
    }
}
public class DiscountCalculator
{
    private List<IDiscount> discounts = new List<IDiscount>();

    public void AddDiscount(IDiscount discount)
    {
        discounts.Add(discount);
    }
    public double CalculateFinalPrice(double amount)
    {
        double finalAmount = amount;
        foreach (var discount in discounts)
        {
            finalAmount = discount.ApplyDiscount(finalAmount);
        }
        return finalAmount;
    }
}
public class OrderProcessor
{
    private IPayment payment;
    private IDelivery delivery;
    private INotification notification;
    private DiscountCalculator discountCalculator;
    public OrderProcessor(IPayment payment, IDelivery delivery, INotification notification, DiscountCalculator discountCalculator)
    {
        this.payment = payment;
        this.delivery = delivery;
        this.notification = notification;
        this.discountCalculator = discountCalculator;
    }
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("=== обработка заказа ===");   
        double totalAmount = order.GetTotalAmount();
        Console.WriteLine($"сумма до скидки: {totalAmount} тг");
        double finalAmount = discountCalculator.CalculateFinalPrice(totalAmount);
        Console.WriteLine($"сумма со скидкой: {finalAmount} тг");
        payment.ProcessPayment(finalAmount);
        delivery.DeliverOrder(order);
        notification.SendNotification("ваш заказ успешно оформлен");
    }
}