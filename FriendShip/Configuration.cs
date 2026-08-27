using Dalamud.Configuration;
using System;

namespace FriendShip;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public bool IsConfigWindowMovable { get; set; } = true;
    public bool SomePropertyToBeSavedAndWithADefault { get; set; } = true;
    
    public void Save()
    {
        FriendShipPlugin.PluginInterface.SavePluginConfig(this);
    }
}
