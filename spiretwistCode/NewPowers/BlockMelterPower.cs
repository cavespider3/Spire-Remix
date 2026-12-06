using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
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

namespace spiretwist.spiretwistCode.NewPowers
{
    public class BlockMelterPower : CustomPowerModel
    {
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerType Type => PowerType.Buff;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [(HoverTipFactory.FromPower<DexterityPower>())];
        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-block_melter_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-block_melter_power.png";

        //public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource){
        //    if (applier is null) return;
        //    if (applier.IsMonster && power is StrengthPower && applier == Owner && applier.Monster is FuzzyWurmCrawler && amount > 0m)
        //    {
        //        await PowerCmd.Apply<BlockMelterPower>(choiceContext, Owner ,1, base.Owner, null);
        //    }
        //}

        public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
        {
            if (command.Attacker != base.Owner || command.TargetSide == base.Owner.Side || !command.DamageProps.IsPoweredAttack())
            {
                return;
            }
            List<Creature> dissolve_targets = new List<Creature>();
            List<List<DamageResult>> list = command.Results.ToList();
            int num = 0;
            foreach (List<DamageResult> item in list)
            {
                List<DamageResult> list2 = item.Where((DamageResult r) => r.Receiver.IsPet).ToList();
                foreach (DamageResult petHit in list2)
                {
                    item.RemoveAll((DamageResult r) => r.Receiver == petHit.Receiver.PetOwner?.Creature);
                }

                if (item.Any((DamageResult r) => r.BlockedDamage > 0))
                {
                    foreach(DamageResult hit in item.Where((DamageResult r) => r.BlockedDamage > 0 && r.WasFullyBlocked))
                    {
                        await PowerCmd.Apply<DexterityPower>(choiceContext, hit.Receiver, -1, base.Owner, null);
                        num++;
                    }
                    
                }
                if (num > 1) break;
            }

        }
    }

}
