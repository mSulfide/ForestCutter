using System.Collections.Generic;

public class GameState
{
    public const string DefaultName = "UnknownSave";

    private string _name;
    private EGameLevel _level = EGameLevel.OakForest;
    private bool _victory = false;

    public string Name => _name;

    public EGameLevel Level
    {
        get => _level;
        set => _level = value;
    }

    public bool Victory
    {
        get => _victory;
        set => _victory = value;
    }

    public GameState(string name = DefaultName)
    {
        _name = name;
    }
}