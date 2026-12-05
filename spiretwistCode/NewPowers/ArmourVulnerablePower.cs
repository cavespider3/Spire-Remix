using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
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

        public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (dealer is null || dealer != base.Owner) return 0m;
            if (!props.IsPoweredAttack())
            {
                return 0m;
            }
            //return if amount meets it or beats it
            if (amount - target.Block >=0) return amount;
            //actual calculations
            decimal percentMultiplier = 1 + (Amount / 100m);
            decimal maxOutput = amount * percentMultiplier;
            //return if maxoutput doesn't break
            if (maxOutput - target.Block <=0) return maxOutput - amount;
            decimal unblocked = (maxOutput - target.Block) / maxOutput;
            return Math.Ceiling((maxOutput - amount) * unblocked);
        }
       
    }
}
