namespace Order.API.Models;

public record Order(int Id, List<int> ProductIds, decimal TotalAmount);