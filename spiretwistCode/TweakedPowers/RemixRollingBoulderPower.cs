using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.TestSupport;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.TweakedPowers
{
    public class RemixRollingBoulderPower : CustomPowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

        public override string? CustomPackedIconPath => ImageHelper.GetImagePath("atlases/power_atlas.sprites/" + "ROLLING_BOULDER_POWER".ToLowerInvariant() + ".tres");
        public override string CustomBigIconPath => ImageHelper.GetImagePath("powers/" + "ROLLING_BOULDER_POWER".ToLowerInvariant() + ".png");

        public override string CustomBigBetaIconPath => ImageHelper.GetImagePath("powers/beta/" + "ROLLING_BOULDER_POWER".ToLowerInvariant() + ".png");

        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2m, ValueProp.Unpowered)];

        public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
        {
            PlayerChoiceContext choiceContext2 = choiceContext;
            if (side == CombatSide.Enemy)
            {
                return;
            }
            Flash();
            if (TestMode.IsOn)
            {
                await DoDamage(choiceContext2, base.CombatState.PlayerCreatures);
            }
            else
            {
                List<Task> damageTasks = new List<Task>();
                NRollingBoulderVfx nRollingBoulderVfx = NRollingBoulderVfx.Create(base.CombatState.PlayerCreatures, base.Amount);
                nRollingBoulderVfx.Connect(NRollingBoulderVfx.SignalName.HitCreature, Callable.From(delegate (NCreature c)
                {
                    damageTasks.Add(DoDamage(choiceContext2, [c.Entity]));
                }));
                SignalAwaiter signalAwaiter = nRollingBoulderVfx.ToSignal(nRollingBoulderVfx, NRollingBoulderVfx.SignalName.Finished);
                NCombatRoom.Instance?.CombatVfxContainer.CallDeferred(Node.MethodName.AddChild, nRollingBoulderVfx);
                await signalAwaiter;
                await Task.WhenAll(damageTasks);
            }

            SetAmount(base.Amount + base.DynamicVars.Damage.IntValue);
        }

        public Task<IEnumerable<DamageResult>> DoDamage(PlayerChoiceContext choiceContext, IEnumerable<Creature> targets)
        {
            return CreatureCmd.Damage(choiceContext, targets, base.Amount, ValueProp.Unpowered, base.Owner);
        }
    }
}
