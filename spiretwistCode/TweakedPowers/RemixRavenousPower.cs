using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.TweakedPowers
{
    public class RemixRavenousPower : CustomPowerModel
    {
        public override LocString Title => new LocString("powers", "RAVENOUS_POWER.title");
        public override LocString Description => new LocString("powers", "RAVENOUS_POWER.description");
        public override string? CustomPackedIconPath => ImageHelper.GetImagePath("atlases/power_atlas.sprites/" + "RAVENOUS_POWER".ToLowerInvariant() + ".tres");
        public override string CustomBigIconPath => ImageHelper.GetImagePath("powers/" + "RAVENOUS_POWER".ToLowerInvariant() + ".png");

        public override string CustomBigBetaIconPath => ImageHelper.GetImagePath("powers/beta/" + "RAVENOUS_POWER".ToLowerInvariant() + ".png");
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[2]
        {
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.Static(StaticHoverTip.Stun)
        };

        public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature target, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
        {
            if (!wasRemovalPrevented && target != base.Owner && target.Side == base.Owner.Side && !base.Owner.IsDead)
            {
                
                Flash();
                SfxCmd.Play("event:/sfx/enemy/enemy_attacks/corpse_slugs/corpse_slugs_ravenous");
                await CreatureCmd.Stun(base.Owner, StunnedMove);
                await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner, base.Amount, base.Owner, null);
            }
        }

        public async Task StunnedMove(IReadOnlyList<Creature> targets)
        {
            SfxCmd.Play("event:/sfx/enemy/enemy_attacks/corpse_slugs/corpse_slugs_ravenous_up_double");
      
        }
    }
}
