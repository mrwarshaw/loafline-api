public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        app.MapPost("/users", async (CreateUserDto command, IUserService userService) =>
        {
            var user = await userService.CreateUserAsync(command);
            return Results.Created($"/users/{user.Id}", user);
        });

        app.MapGet("/users/{id:guid}", async (Guid id, IUserService userService) =>
        {
            var user = await userService.GetUserByIdAsync(id);                        
            return user is not null ? Results.Ok(user) : Results.NotFound();
        });

        app.MapGet("/users", async (IUserService userService) =>
        {
            var users = await userService.GetAllUsersAsync();
            return Results.Ok(users);
        });

        app.MapPut("/users/{id:guid}", async (Guid id, UpdateUserDto command, IUserService userService) =>
        {
            await userService.UpdateUserAsync(id, command);
            return Results.NoContent();
        });

        app.MapDelete("/users/{id:guid}", async (Guid id, IUserService userService) =>
        {
            await userService.DeleteUserAsync(id);
            return Results.NoContent();
        });
    }
}