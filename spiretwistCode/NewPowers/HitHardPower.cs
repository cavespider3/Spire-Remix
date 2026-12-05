using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class HitHardPower : CustomPowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-hit_hard_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-hit_hard_power.png";
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block),HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>()];

        public override async Task AfterBlockBroken(PlayerChoiceContext choiceContext, Creature target, Creature? breaker)
        {
            if (choiceContext.GameActionType == MegaCrit.Sts2.Core.Entities.Multiplayer.GameActionType.CombatPlayPhaseOnly) return;
            if (breaker == Owner && target != Owner)
            {
                await PowerCmd.Apply<WeakPower>(choiceContext, target, Amount, Owner,null);
                await PowerCmd.Apply<VulnerablePower>(choiceContext, target, Amount, Owner,null);
            }
        }
    }
}
