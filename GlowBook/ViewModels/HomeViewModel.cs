using GlowBook.Models;

namespace GlowBook.ViewModels;

public class HomeViewModel
{
    public List<Service> FeaturedServices { get; set; } = new();
}