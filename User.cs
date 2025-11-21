namespace dotnet_API
{

public class User
{
    public int Id {get; set;}
    public string Name  {get; set;} = string.Empty; //remover warning de "null"
    public int Idade  {get; set;}
    
}
}