using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace LambdaChampions;

public class Function
{

    public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine($"Inicio de request");
        context.Logger.LogLine($"Método: {request.HttpMethod}, Path: {request.Path}");
        int contador = 1;
        switch (request.HttpMethod)
        {
            case "GET":
                if (request.QueryStringParameters != null &&
                    request.QueryStringParameters.TryGetValue("team", out string team))
                {
                    PlayersService service = new PlayersService();
                    var players = await service.GetPlayers(team);

                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 200,
                        Body = JsonConvert.SerializeObject(players),
                        Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
                    };
                }

                return new APIGatewayProxyResponse
                {
                    StatusCode = 400,
                    Body = "Missing team parameter",
                };
            case "POST":
                PlayersService playersService = new PlayersService();
                await playersService.CreatePlayer(request);
                return new APIGatewayProxyResponse
                {
                    StatusCode = 200,
                    Body = "Player created",
                    Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
                };
            default:
                return new APIGatewayProxyResponse
                {
                    StatusCode = 405,
                    Body = JsonConvert.SerializeObject(new { error = "Method not allowed" }),
                    Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
                };
        }
    }
    
}
