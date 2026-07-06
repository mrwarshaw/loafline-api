public static class LoafEndpoints
{
    public static void MapLoafEndpoints(this WebApplication app)
    {
        app.MapPost("/loaves", async (CreateLoafDto command, ILoafService loafService) =>
        {
            var loaf = await loafService.CreateLoafAsync(command);
            return Results.Created($"/loaves/{loaf.id}", loaf);
        });

        app.MapGet("/loaves/{id:guid}", async (Guid id, ILoafService loafService) =>
        {
           var loaf = await loafService.GetLoafByIdAsync(id);
           return loaf is null ? Results.NotFound() : Results.Ok(loaf);           
        });

        app.MapGet("/loaves", async (ILoafService loafService) =>
        {
           return await loafService.GetAllLoavesAsync();
        });

        app.MapPut("/loaves/{id:guid}", async (Guid id, UpdateLoafDto command, ILoafService loafService) =>
        {
           await loafService.UpdateLoafAsync(id, command);
           return Results.NoContent(); 
        });

        app.MapDelete("/loaves/{id:guid}", async (Guid id, ILoafService loafService) =>
        {
           await loafService.DeleteLoafAsync(id);
           return Results.NoContent(); 
        });
    }
}