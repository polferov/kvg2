using Microsoft.AspNetCore.Mvc;

namespace Backend;

static class Endpoints
{
    public static void MapEndpoints(this IEndpointRouteBuilder ep)
    {
        var api = ep.MapGroup("api");
        api.MapGet("stops", GetStops);
        api.MapPost("stops/{**query}", AddStops);
        api.MapGet("info/{id}/{mode}", GetInfo);
    }

    private static IReadOnlyCollection<Stop> GetStops(Cache cache)
    {
        return cache.GetStops();
    }

    private static async Task<AddStopsResult> AddStops([FromRoute]string query, KvgClient client, Cache cache)
    {
        var stops = await client.LookupStops(query);
        var result = await cache.AddStopsAsync(stops);
        return result;
    }

    private static async Task<IResult> GetInfo([FromRoute] string id, [FromRoute] string mode, KvgClient client)
    {
        if(!id.All(char.IsAsciiDigit))
            return Results.BadRequest("stop id must consist of digits");
        if(mode is not ("arrival" or "departure"))
            return Results.BadRequest("mode must be 'arrival' or 'departure'");

        var info = await client.GetInfo(id, mode);
        return Results.Ok(info);
    }
}