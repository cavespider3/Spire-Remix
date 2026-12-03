using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.TopBar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode
{
    public class RemixTopBarConfig : TopBarAscensionIconConfig
    {
        public readonly bool _isMultiplayer;

        protected override string TexturePath => ImageHelper.GetImagePath("atlases/ui_atlas.sprites/top_bar/top_bar_ascension.tres");

        public override Color FontColor => new Color(1f, 0.964706f, 0.886275f);

        public override Color FontOutlineColor
        {
            get
            {
                return new Color("004759");
            }
        }

        public override float Hue
        {
            get
            {
                return 0.7f;
            }
        }

        public override float Value
        {
            get
            {
                    return 1f;
            }
        }

        public RemixTopBarConfig(bool isMultiplayer)
        {
            _isMultiplayer = isMultiplayer;
        }
    }
}
