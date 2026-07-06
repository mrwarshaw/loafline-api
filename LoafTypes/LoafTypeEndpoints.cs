public static class LoafTypeEndpoints
{
    public static void MapLoafTypeEndpoints(this WebApplication app)
    {
        app.MapPost("/loaf-types", async (CreateLoafTypeDto command, ILoafTypeService loafTypeService) =>
        {
            var loafType = await loafTypeService.CreateLoafTypeAsync(command);
            return Results.Created($"/loaf-types/{loafType.id}", loafType);
        });

        app.MapGet("/loaf-types/{id:guid}", async (Guid id, ILoafTypeService loafTypeService) =>
        {
            var loafType = await loafTypeService.GetLoafTypeByIdAsync(id);
            return loafType is not null ? Results.Ok(loafType) : Results.NotFound();
        });

        app.MapGet("/loaf-types", async (ILoafTypeService loafTypeService) =>
        {
           var loafTypes = await loafTypeService.GetAllLoafTypesAsync();
           return Results.Ok(loafTypes); 
        });

        app.MapPut("/loaf-types/{id:guid}", async (Guid id, UpdateLoafTypeDto command, ILoafTypeService loafTypeService) =>
        {
           await loafTypeService.UpdateLoafTypeAsync(id, command);
           return Results.NoContent();
        });

        app.MapDelete("/loaf-types/{id:guid}", async (Guid id, ILoafTypeService loafTypeService) =>
        {
           await loafTypeService.DeleteLoafTypeAsync(id);
           return Results.NoContent(); 
        });
    }
}