using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly IProductNotifier _notifier;

    public ProductController(IProductRepository repository, IProductNotifier notifier)
    {
        _repository = repository;
        _notifier = notifier;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts(CancellationToken cancellationToken)
    {
        var products = await _repository.GetRecentAsync(cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> AddProduct([FromBody] Product product, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Product name is required.");
        }

        if (product.Price < 0)
        {
            return BadRequest("Price must be non-negative.");
        }

        product.CreatedAt = DateTime.UtcNow;
        await _repository.AddAsync(product, cancellationToken);

        await _notifier.NotifyChangeAsync("Insert", product, cancellationToken);

        return Ok(product);
    }
}
