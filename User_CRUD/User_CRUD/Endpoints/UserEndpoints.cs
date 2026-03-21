using User_CRUD.DTO;
using User_CRUD.Interface;
using User_CRUD.Models;

namespace User_CRUD.Endpoints
{
    public class UserEndpoints
    {
        internal static void Map(WebApplication app)
        {
            //GetById
            app.MapGet("/users/GetById/{id}", async (string id,IUserRepository userRepository) =>
            {
                //return Results.Ok(user);
                return await userRepository.GetById(id);
            } );
            //GetByName
            app.MapGet("/users/GetByName/{name}", async (string name,IUserRepository userRepository) =>
            {
                //return Results.Ok(user); 
                return await userRepository.GetByName(name);
            });
            //Add
            app.MapPost("/users/Add", async (UserDTO userDTO, IUserRepository userRepository) =>
            {
                // This is a placeholder for the actual implementation to create a new user.
                // You would typically read the user data from the request body and call a service or repository method to save it to the database.
                //return Results.Ok(userDTO); 
                return await userRepository.Add(userDTO);
            });
            //Update
            app.MapPut("/users/Update/{id}", (string id,User user, IUserRepository userRepository) =>
            {
                Console.WriteLine($"Received update request for user with ID: {id}");
                return userRepository.Update(id, user) ? Results.Ok() : Results.NotFound();
                //Results.Ok(user); //userRepository.Update(user);
            });
            //Delete
            app.MapDelete("/users/Delete/{id}", (string id,IUserRepository userRepository) =>
            {
                // This is a placeholder for the actual implementation to delete a user by ID.
                // You would typically read the user ID from the route parameter and call a service or repository method to delete the user from the database.
                //return Results.Ok();

                return userRepository.Delete(id) ? Results.Ok() : Results.NotFound();
            });
        }
    }
}
