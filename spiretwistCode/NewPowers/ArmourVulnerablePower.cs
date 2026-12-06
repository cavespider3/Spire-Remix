using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class ArmourVulnerablePower : CustomPowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;
        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-armour_vulnerable_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-armour_vulnerable_power.png";

        public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
        {
            if (dealer == base.Owner && dealer != null && props.IsPoweredAttack())
            {
                if (result.WasFullyBlocked && result.TotalDamage > 0)
                    await CreatureCmd.Damage(choiceContext, target, Math.Min(Amount, result.TotalDamage), ValueProp.Unblockable, Owner);
            }
        }

    }
}
