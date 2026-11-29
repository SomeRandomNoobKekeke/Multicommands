using Barotrauma;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs;
using System.IO;
using System.Xml;

namespace Multicommands
{
  public partial class Mod : IAssemblyPlugin
  {
    public static string XMLSafeModName = "Multicommands_x0020__x005B_source_x005D_";

    public static Settings Settings { get; private set; } = new Settings();
    public IPluginManagementService PluginService { get; set; }
    public ContentPackage Package;

    public partial void InitBuildSpecific()
    {
      if (!PluginService.TryGetPackageForPlugin<Mod>(out Package))
      {
        throw new ExecutionEngineException("how are you running this code then?");
      }



      // Settings.Load(Path.Combine(Package.Dir, "Settings.xml"));
    }
    public partial void DisposeBuildSpecific()
    {

    }

    public void Initialize() => Init();
    public void OnLoadCompleted() { }
    public void PreInitPatching() { }

  }

}

