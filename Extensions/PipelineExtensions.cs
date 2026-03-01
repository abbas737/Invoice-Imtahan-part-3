using ASP.NET_imtahan_Project.Middleware;

namespace ASP.NET_imtahan_Project.Extensions;

public static class PipelineExtensions
{
    public static WebApplication UseInvoicePipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Invoice API v1");
                options.RoutePrefix = string.Empty;
                options.EnableFilter();
                options.EnableTryItOutByDefault();
                options.DisplayRequestDuration();
                options.EnablePersistAuthorization();
            });
        }

        app.UseHttpsRedirection();

        app.UseCors("InvoicePolicy");

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseMiddleware<InvoiceExceptionMiddleware>();

        app.MapControllers();

        return app;
    }
}

   
