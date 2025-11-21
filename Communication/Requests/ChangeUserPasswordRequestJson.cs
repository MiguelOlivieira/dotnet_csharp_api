namespace dotnet_API{
public class ChangeUserPasswordRequestJson
{
    public string CurrentPassword {get; set;} = string.Empty;

    public string NewPassword {get; set;} = string.Empty;
}
}