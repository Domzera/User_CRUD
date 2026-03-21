namespace User_CRUD.Endpoints
{
    public class BeginEndpoint
    {
        internal static void Map(WebApplication app)
        {
            //Begin
            app.MapGet("/user/begin", () =>
            {
                Console.WriteLine("User begin endpoint called.");
                //return Results.Redirect("/index.html");
                return Results.Text("Wellcome to Piligrim!");
            });
        }
    };
}