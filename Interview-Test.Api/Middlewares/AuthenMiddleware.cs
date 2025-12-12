using System.Security.Cryptography;
using System.Text;

namespace Interview_Test.Middlewares;

public class AuthenMiddleware : IMiddleware
{
    private const string hashedKey = "eb7d2b3adb63ca7d7b2e085b6082d9804f303ce96307721e1f9f28db1e99d33ce5794ef66b01ce51099dcc3cdbc20499c220f2c106313d9cc053062303108f30"; 
    //"<your hash sha512 x-api-key>";
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        string apiKeyHeader = context.Request.Headers["x-api-key"].ToString();

        if (string.IsNullOrEmpty(apiKeyHeader))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        var hashedInput = ComputeSha512(apiKeyHeader);

        if (!hashedInput.Equals(hashedKey, StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        await next(context);
    }

    private string ComputeSha512(string rawData)
    {
        using (var sha512 = SHA512.Create())
        {
            byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder builder = new StringBuilder();

            foreach (var b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
    }
}