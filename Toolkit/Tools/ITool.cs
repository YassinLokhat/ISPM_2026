using Upsilon.Common.Forms;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.Toolkit.Tools
{
   public interface ITool : IYWindow
   {
      YRawArgumentParser ArgumentParser { get; }

      void Parse(string args);
      string GetHelp();
   }
}
