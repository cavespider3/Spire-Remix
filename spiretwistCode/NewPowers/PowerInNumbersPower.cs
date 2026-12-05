using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MegaCrit.Sts2.Core.Models.Powers.AdaptablePower;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class PowerInNumbersPower : CustomPowerModel
    {
        public override PowerStackType StackType => PowerStackType.Counter;

        public override PowerType Type => PowerType.Buff;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<StrengthPower>()];

        protected override IEnumerable<DynamicVar> CanonicalVars => [new("Confidence",0m), new("_Confidence", 0m)];
        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-power_in_numbers_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-power_in_numbers_power.png";

        public override int DisplayAmount => DynamicVars["Confidence"].IntValue * 25;
        //public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource){
        //    if (applier is null) return;
        //    if (applier.IsMonster && power is StrengthPower && applier == Owner && applier.Monster is FuzzyWurmCrawler && amount > 0m)
        //    {
        //        await PowerCmd.Apply<BlockMelterPower>(choiceContext, Owner ,1, base.Owner, null);
        //    }
        //}

        public void UpdateCount(IReadOnlyList<Creature> participants)
        {
            DynamicVars["Confidence"].BaseValue = participants.Count(creature => creature.Side == Owner.Side && creature.IsAlive && creature != Owner);
            if (DynamicVars["_Confidence"].IntValue != DynamicVars["Confidence"].IntValue)
            {
                Flash();
                DynamicVars["_Confidence"].BaseValue = DynamicVars["Confidence"].IntValue;
            }
        }
        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if(side == CombatSide.Player)
            {
                UpdateCount(participants);
            }
        }

        public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (base.Owner != dealer)
            {
                return 0m;
            }

            if (!props.IsPoweredAttack())
            {
                return 0m;
            }

            return base.Amount;
        }

        public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (target != base.Owner)
            {
                return 1m;
            }

            if (!props.IsPoweredAttack())
            {
                return 1m;
            }

            decimal num = 1m + DynamicVars["Confidence"].BaseValue * 25m / 100m;
            if (dealer != null)
            {
                PaperPhrog paperPhrog = dealer.Player?.GetRelic<PaperPhrog>();
                if (paperPhrog != null)
                {
                    num = paperPhrog.ModifyVulnerableMultiplier(target, num, props, dealer, cardSource);
                }

                CrueltyPower crueltyPower = dealer.GetPower<CrueltyPower>() ?? dealer.PetOwner?.Creature.GetPower<CrueltyPower>();
                if (crueltyPower != null)
                {
                    num = crueltyPower.ModifyVulnerableMultiplier(target, num, props, dealer, cardSource);
                }
            }

            DebilitatePower power = target.GetPower<DebilitatePower>();
            if (power != null)
            {
                num = power.ModifyVulnerableMultiplier(target, num, props, dealer, cardSource);
            }

            return num;
        }
    }

}
