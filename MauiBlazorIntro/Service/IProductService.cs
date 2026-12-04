using System;
using System.Collections.Generic;
using System.Text;

using MauiBlazorIntro.Models;

namespace MauiBlazorIntro.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetProducts();

    Product? GetProductById(int id);
}
