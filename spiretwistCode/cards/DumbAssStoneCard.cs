using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Runs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.cards
{
    [Pool(typeof(StatusCardPool))]
    public class DumbAssStoneCard : CustomCardModel
    {
        public DumbAssStoneCard() : base(1,CardType.Status,CardRarity.Status,TargetType.None)
        {

        }
        public override string PortraitPath => "res://spiretwist/images/card/stone_of_doom.png";
        
        public override TargetType TargetType => TargetType.None;
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain,CardKeyword.Exhaust,MainFile.Constant];

        public override CardType Type => CardType.Status;

       
        public override async Task AfterCardEnteredCombat(CardModel card)
        {
            if(RunManager.Instance is not null && RunManager.Instance.State.GameMode == GameMode.Dread && card == this)
            {
                this.EnchantInternal(ModelDb.Enchantment<PerfectFit>().ToMutable(), 1m);
            }
        }
    }
}
