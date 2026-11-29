using UnityEngine;

public class IslandSelectButton : MonoBehaviour
{
    [SerializeField] private EGameLevel _level;
    public void ClickHandler()
    {
        if (Context.Exist() && Context.Game.IsPlaying())
            Context.Game.LoadLevel(_level);
    }
}
