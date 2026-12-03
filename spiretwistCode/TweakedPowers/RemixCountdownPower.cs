using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.TweakedPowers
{
    internal class RemixCountdownPower : CustomPowerModel
    {
        public override string? CustomPackedIconPath => ImageHelper.GetImagePath("atlases/power_atlas.sprites/" + "COUNTDOWN_POWER".ToLowerInvariant() + ".tres");
        public override string CustomBigIconPath => ImageHelper.GetImagePath("powers/" + "COUNTDOWN_POWER".ToLowerInvariant() + ".png");

        public override string CustomBigBetaIconPath => ImageHelper.GetImagePath("powers/beta/" + "COUNTDOWN_POWER".ToLowerInvariant() + ".png");

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [(HoverTipFactory.FromPower<DoomPower>())];

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (participants.Contains(base.Owner))
            {
                Flash();
                foreach (var participant in combatState.Players.Where(x => x.Creature.IsAlive))
                {
                    if (participant != null)
                    {
                        await PowerCmd.Apply<DoomPower>(new ThrowingPlayerChoiceContext(), participant.Creature, base.Amount, base.Owner, null);
                    }
                }
            }
        }
    }
}
