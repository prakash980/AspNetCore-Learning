namespace FirstCoreWebApplication
{
    public class Program
    {
        // Entry point to the application.
        public static void Main(string[] args)
        {
            // Step 1: Creating the Web Host and Services.
            var builder = WebApplication.CreateBuilder(args);

            //Step 2: Building the Application.
            var app = builder.Build();

            //Step 3: Setting up Endpoints, Routing and Middleware Components.
            app.MapGet("/", () => "Welcome to .NET 8");

            // 1. Middleware Components - Middleware component is a small piece of code that sits between the client request and the final response, and can look, change, or stop the request/response as it passes through your application.

            // 2. Routing - It is a mechanism that matches the incoming URL + HTTP method and decides which endpoint should handle the request.

            // 3. Endpoints - It is where the request gets finally handled and a response is generated. Endpoints are where your controller actions or minimal APIs live.
            // How endpoints are Defined - Using MapX() methods. eg. app.MapControllers();

            //Step 4: Running the Application.
            app.Run();
        }
    }
}
