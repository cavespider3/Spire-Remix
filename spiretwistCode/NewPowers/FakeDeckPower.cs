using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class FakeDeckPower : CustomPowerModel
    {
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerType Type => PowerType.Debuff;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Ethereal)];

        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-fake_deck_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-fake_deck_power.png";

        public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
        {
            List<CardModel> cursed = shuffler.Piles.First(x => x.Type == MegaCrit.Sts2.Core.Entities.Cards.PileType.Draw).Cards.ToList().FindAll(x => !x.Keywords.Contains(MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Ethereal));

            if (cursed.Count > 0)
            {
                int cleansingCount = cursed.Count / 4;
                for (int i = 0; i < cleansingCount; i++)
                {
                    cursed = shuffler.Piles.First(x => x.Type == MegaCrit.Sts2.Core.Entities.Cards.PileType.Draw).Cards.ToList().FindAll(x => !x.Keywords.Contains(MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Ethereal));
                    CardModel target = shuffler.RunState.Rng.CombatCardSelection.NextItem(cursed);
                    CardCmd.ApplyKeyword(target,MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Ethereal);
                    target._energyCost.AddThisCombat(1);
                }
            }
        }
    }
}
