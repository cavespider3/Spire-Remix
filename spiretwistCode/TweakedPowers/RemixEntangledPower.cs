using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.TweakedPowers
{
    internal class RemixTangledPower : CustomPowerModel
    {

        public override string? CustomPackedIconPath => ImageHelper.GetImagePath("atlases/power_atlas.sprites/" + "TANGLED_POWER".ToLowerInvariant() + ".tres");
        public override string CustomBigIconPath => ImageHelper.GetImagePath("powers/" + "TANGLED_POWER".ToLowerInvariant() + ".png");

        public override string CustomBigBetaIconPath => ImageHelper.GetImagePath("powers/beta/" + "TANGLED_POWER".ToLowerInvariant() + ".png");

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
        public override int DisplayAmount => DynamicVars["Countdown"].IntValue;
        protected override IEnumerable<DynamicVar> CanonicalVars => [(new DynamicVar("Countdown", 2m)), (new DynamicVar("count", 3m))];

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [(HoverTipFactory.FromPower<TangledPower>())];

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (participants.Contains(base.Owner))
            {
                Flash();
                base.DynamicVars["Countdown"].BaseValue--;
                InvokeDisplayAmountChanged();
                if (base.DynamicVars["Countdown"].IntValue <= 0)
                {
                    foreach (var participant in combatState.Players.Where(x => x.Creature.IsAlive))
                    {
                        if (participant != null)
                        {
                            await PowerCmd.Apply<TangledPower>(new ThrowingPlayerChoiceContext(), participant.Creature, 1m, participant.Creature, null);
                        }
                    }
                    base.DynamicVars["Countdown"].BaseValue = 2m;
                    InvokeDisplayAmountChanged();
                }
              
            }
        }
    }
}
