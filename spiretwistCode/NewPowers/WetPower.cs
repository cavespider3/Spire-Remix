using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class WetPower : CustomPowerModel
    {
        public class Data
        {
            public readonly HashSet<CardModel> washedCards = new HashSet<CardModel>();
        }
        public override PowerType Type => PowerType.Debuff;

        public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

        public override PowerStackType StackType => PowerStackType.Counter;
        
        protected override IEnumerable<DynamicVar> CanonicalVars => [(new DynamicVar("DrawsLeft", 3m)), (new DynamicVar("Power", 3m))];

        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-wet_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-wet_power.png";

        public override int DisplayAmount => base.DynamicVars["DrawsLeft"].IntValue;

        public override async Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
        {
            base.DynamicVars["Power"].BaseValue = amount;
            base.DynamicVars["DrawsLeft"].BaseValue = amount;
        }

        protected override object InitInternalData()
        {
            return new Data();
        }

        public override async Task AfterCardDrawnEarly(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
        {
            if (fromHandDraw)
            {
                Data data = GetInternalData<Data>();
                Flash();
                if (base.DynamicVars["DrawsLeft"].IntValue <= 0)
                {
                    await CardCmd.MoveToResultPileWithoutPlaying(choiceContext,card);
                    if (!data.washedCards.Contains(card) && !card.Keywords.Contains(CardKeyword.Unplayable))
                    {
                        data.washedCards.Add(card);
                        card._energyCost.AddThisCombat(1);
                    }
                    base.DynamicVars["DrawsLeft"].BaseValue = base.DynamicVars["Power"].IntValue + 1;
                    await CardPileCmd.Draw(choiceContext, 1, base.Owner.Player);
                    InvokeDisplayAmountChanged();
                    
                }
                else
                {
                    base.DynamicVars["DrawsLeft"].BaseValue--;
                    InvokeDisplayAmountChanged();
                }
            }
        }


    }
}
