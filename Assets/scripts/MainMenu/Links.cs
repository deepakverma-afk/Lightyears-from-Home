using UnityEngine;

public class Links : MonoBehaviour
{
    // to itch or steam
    public void OpenItch()
    {
        Application.OpenURL("https://deestudios.itch.io/");
    }
    // change link when expires
    public void OpenDisc()
    {
        Application.OpenURL("https://discord.gg/3FWZ8bGYf7");
    }
}

