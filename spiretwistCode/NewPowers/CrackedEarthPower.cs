using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using spiretwist.spiretwistCode.cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    /// <summary>
    /// Stoned.
    /// </summary>
    public class CrackedEarthPower : CustomPowerModel
    {
        public override PowerStackType StackType => PowerStackType.Counter;

        public override PowerType Type => PowerType.Debuff;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard(ModelDb.Card<DumbAssStoneCard>())];

        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-cracked_earth_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-cracked_earth_power.png";

        public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
        {
            if (applier.IsPlayer)
            {
                await CardPileCmd.AddToCombatAndPreview<DumbAssStoneCard>(applier, PileType.Discard, Amount, null);
            }

        }
        
        
        public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
        {
                await CardPileCmd.AddToCombatAndPreview<DumbAssStoneCard>(shuffler.Creature, PileType.Discard, Amount, null);
        }
    }
}
