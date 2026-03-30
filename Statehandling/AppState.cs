namespace Statehandling;

public class AppState
{
    private string _message = "Default App-Wide Message";
    public string Message
    {
        get => _message;
        set
        {
            if (_message != value)
            {
                _message = value;
                NotifyStateChanged();
            }
        }
    }

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();
}
