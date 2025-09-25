
class Team
{
    private string[] players = new string[5];

    public string this[int index]
    {
        get => players[index];
        set => players[index] = value;
    }
}

