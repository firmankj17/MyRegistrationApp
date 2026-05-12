using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using MyApp.Contract.Features.Biodata;
using MyApp.Host.Data;

namespace MyApp.Host.Features.Biodata;

public static class BiodataEndpoint
{
    public static void MapBiodataEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/biodata", [Authorize] async (
            BiodataRequest req,
            MyAppDbContext db,
            HttpContext http) =>
        {
            var userIdClaim =
                http.User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Results.Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var handler =
                new CreateBiodataHandler(db);

            var result =
                await handler.Handle(req, userId);

            return Results.Ok(result);
        });

        app.MapGet("/biodata", [Authorize] async (
            MyAppDbContext db,
            HttpContext http) =>
        {
            var handler = new GetBiodataHandler(db);

            var result = await handler.Handle(http.User);

            return Results.Ok(result);
        });
        app.MapGet("/biodata/{id}", [Authorize] async (
            int id,
            MyAppDbContext db,
            HttpContext http) =>
        {
            var handler = new GetDetailBiodataHandler(db);

            var result = await handler.Handle(
                id,
                http.User,
                false);

            if (result == null)
            {
                return Results.NotFound(new
                {
                    Message = "Data tidak ditemukan"
                });
            }

            return Results.Ok(result);
        });

        app.MapPut("/biodata/{id}", [Authorize] async (
            int id,
            BiodataRequest req,
            MyAppDbContext db,
            HttpContext http) =>
        {
            var handler = new UpdateBiodataHandler(db);

            var result = await handler.Handle(
                id,
                req,
                http.User,
                false);

            return Results.Ok(result);
        });

        app.MapDelete("/biodata/{id}", [Authorize] async (
            int id,
            MyAppDbContext db,
            HttpContext http) =>
        {
            var userIdClaim =
                http.User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Results.Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var handler =
                new DeleteBiodataHandler(db);

            var result =
                await handler.Handle(
                    id,
                    userId,
                    false);

            return Results.Ok(result);
        });
    }
}