namespace LambdaChampions;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

public class PlayersRepository
{
    private readonly AmazonDynamoDBClient _dynamo;
    private const string TableName = "Players";

    public PlayersRepository()
    {
        _dynamo = new AmazonDynamoDBClient();
    }

    public async Task PostPlayerAsync(Player player)
    {
        var request = new PutItemRequest
        {
            TableName = "Players",
            Item = new Dictionary<string, AttributeValue>
            {
                { "Team", new AttributeValue { S = player.Team } },
                { "IdPlayer", new AttributeValue { N = player.IdPlayer.ToString() } },
                { "Name", new AttributeValue { S = player.Name } },
                { "Position", new AttributeValue { S = player.Position } },
            }
        };
        await _dynamo.PutItemAsync(request);
    }

    //primero el partition key seguido del sort key
    public async Task DeletePlayerAsync(string team, int idPlayer)
    {
        var request = new DeleteItemRequest
        {
            TableName = TableName,
            Key = new Dictionary<string, AttributeValue>
            {
                { "Team", new AttributeValue { S = team } },
                { "IdPlayer", new AttributeValue { N = idPlayer.ToString() } }
            }
        };
        await _dynamo.DeleteItemAsync(request);
    }

    public async Task<List<Player>> GetPlayersAsync(string team)
    {
        var request = new QueryRequest
        {
            TableName = TableName,
            KeyConditionExpression = "Team = :t",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                { ":t", new AttributeValue { S = team } },
            }
        };
        var response = await _dynamo.QueryAsync(request);
        return response.Items.Select(item =>  new Player
        {
            Team = item["Team"].S,
            IdPlayer = int.Parse(item["IdPlayer"].N),
            Name = item["Name"].S,
            Position = item["Position"].S
        }).ToList();    
    }


}