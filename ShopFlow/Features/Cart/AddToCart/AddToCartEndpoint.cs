using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using ShopFlow.Data;
using ShopFlow.Entities;

namespace ShopFlow.Features.Cart.AddToCart;

public static class AddToCartEndpoint
{
    public static void MapAddToCartEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/cart/items", async (
            AddToCartRequest request,
            AppDbContext db,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            // 1. Validate request DTO using DataAnnotations
            var validationErrors = Validate(request);
            if (validationErrors.Count > 0)
            {
                return Results.BadRequest(new { Errors = validationErrors });
            }

            // 2. Identify current user (fallback to default "1" if header not present)
            var userId = httpContext.Request.Headers["X-User-Id"].ToString();
            if (string.IsNullOrWhiteSpace(userId))
            {
                userId = "1";
            }

            // 3. Check whether the product exists
            var product = await db.Products
                .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
            if (product == null)
            {
                return Results.NotFound(new { Message = $"Product with ID {request.ProductId} does not exist." });
            }

            // 4. Retrieve or create the user's cart
            var cart = await db.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            if (cart == null)
            {
                cart = new Entities.Cart { UserId = userId };
                db.Carts.Add(cart);
            }

            // 5. Check if the product already exists in the user's cart
            var cartItem = cart.CartItems
                .FirstOrDefault(ci => ci.ProductId == request.ProductId);

            if (cartItem != null)
            {
                cartItem.Quantity += request.Quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    Cart = cart,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity
                };
                cart.CartItems.Add(cartItem);
            }

            // 6. Save changes to DB
            await db.SaveChangesAsync(cancellationToken);

            // 7. Return 201 Created with the response DTO
            var response = new AddToCartResponse
            {
                CartItemId = cartItem.Id,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                Message = "Product added to cart successfully."
            };

            return Results.Created($"/api/cart/items/{cartItem.Id}", response);
        })
        .WithName("AddToCart")
        .WithOpenApi();
    }

    private static List<string> Validate(AddToCartRequest request)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(request);
        Validator.TryValidateObject(request, context, validationResults, validateAllProperties: true);
        return validationResults
            .Select(r => r.ErrorMessage ?? "Validation error")
            .ToList();
    }
}
