namespace MinimalApi.Domain.ModelViews;

public class ErrorMessages
{
    public List<string> Errors { get; set; } = [];
    public bool IsValid { get => Errors.Count == 0; }
    public bool IsNotValid { get => Errors.Count > 0; }

    public void AddError(string message)
    {
        Errors.Add(message);
    }

}
