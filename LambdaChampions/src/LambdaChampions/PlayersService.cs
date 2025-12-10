using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
namespace LambdaChampions;

public class PlayersService
{
    public async Task deletePlayer(APIGatewayProxyRequest request)
    {
        
    }
    public async Task  CreatePlayer(APIGatewayProxyRequest request)
    {
        PlayersRepository _repository = new PlayersRepository();
        Player? player = JsonConvert.DeserializeObject<Player>(request.Body);
        await  _repository.PostPlayerAsync(player);
    }

    public async Task<List<Player>> GetPlayers(string team)
    {
        PlayersRepository _repository = new PlayersRepository();
        return await _repository.GetPlayersAsync(team);
    }
}