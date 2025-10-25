using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker.Extensions.Sql;
using Newtonsoft.Json;
using Microsoft.Azure.Functions.Worker.Http;

namespace AzureSQL.ToDo;

public static class HttpExample

{
    // private readonly ILogger<HttpExample> _logger;

    // public HttpExample(ILogger<HttpExample> logger)
    // {
    //     _logger = logger;
    // }

    [Function("HttpExample")]
    public static async Task<OutputType> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "AddTodoitem")] HttpRequestData req,
        FunctionContext executionContext)
    {
        var logger = executionContext.GetLogger("HttpExample");
        logger.LogInformation("C# HTTP trigger function processed a request.");
        var message = "Welcome to Azure Functions!";

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        ToDoItem todoitem = JsonConvert.DeserializeObject<ToDoItem>(requestBody);

        // generate a new id for the employee
        todoitem.Id = Guid.NewGuid();

        return new OutputType()
        {
            ToDoItem = new ToDoItem
            {
                Id = System.Guid.NewGuid(),
                title = message,
                completed = false,
                url = ""
            },
            HttpResponse = req.CreateResponse(System.Net.HttpStatusCode.Created)
        };

    }
}

public class ToDoItem
{
    public Guid Id { get; set; }
    public int? order { get; set; }
    public string title { get; set; }
    public string url { get; set; }
    public bool? completed { get; set; }
}

public class OutputType
{
    [SqlOutput("dbo.ToDo", connectionStringSetting: "SqlConnectionString")]
    public ToDoItem ToDoItem { get; set; }
    public HttpResponseData HttpResponse { get; set; }
}
