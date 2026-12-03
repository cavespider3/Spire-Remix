using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.TweakedPowers
{
    public class RemixArsenalPower : CustomPowerModel
    {
        public override string? CustomPackedIconPath => ImageHelper.GetImagePath("atlases/power_atlas.sprites/" + "ARSENAL_POWER".ToLowerInvariant() + ".tres");
        public override string CustomBigIconPath => ImageHelper.GetImagePath("powers/" + "ARSENAL_POWER".ToLowerInvariant() + ".png");

        public override string CustomBigBetaIconPath => ImageHelper.GetImagePath("powers/beta/" + "ARSENAL_POWER".ToLowerInvariant() + ".png");

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [(HoverTipFactory.FromPower<StrengthPower>())];

        public override async Task AfterCardEnteredCombat(CardModel card) 
             {
                if (card.Type == MegaCrit.Sts2.Core.Entities.Cards.CardType.Status)
                    Flash();
                    await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Owner, base.Amount, base.Owner, null);
                
            }
        
    }
}
