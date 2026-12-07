using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Afflictions;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;
using spiretwist.spiretwistCode;
using spiretwist.spiretwistCode.NewPowers;
using spiretwist.spiretwistCode.TweakedPowers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BaseLib.Utils.BetaMainCompatibility;

namespace spiretwist.spiretwistCode
{
    public class RemixMode() : CustomSingletonModel(HookType.Combat)
    {

        public override bool ShouldReceiveCombatHooks => true;

        public override async Task AfterCreatureAddedToCombat(Creature creature)
        {
            if (MainFile.RemixActiveInRun)
            {
                if (creature.IsMonster && creature.Monster is EyeWithTeeth || creature.Monster is Parafright)
                        await PowerCmd.Apply<NemesisPower>(new ThrowingPlayerChoiceContext(), creature, 1m, creature, null);
                if (creature.IsMonster && creature.Monster is Wriggler )             
                        await PowerCmd.Apply<RemixRavenousPower>(new ThrowingPlayerChoiceContext(), creature, 2m, creature, null);
            }
        }
        public override async Task BeforeCombatStart()
        {
            if (!MainFile.RemixActiveInRun) return;
            CombatSide side = (NRun.Instance._state.CurrentRoom as CombatRoom).CombatState.CurrentSide;
            IReadOnlyList<Creature> participants = (NRun.Instance._state.CurrentRoom as CombatRoom).CombatState.Creatures;
            ICombatState combatState = (NRun.Instance._state.CurrentRoom as CombatRoom).CombatState;

            #region Act 1A
            if (combatState.Enemies.Any(x => x.Monster is FuzzyWurmCrawler))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is FuzzyWurmCrawler))
                    {
                        await PowerCmd.Apply<BlockMelterPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is Nibbit))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Nibbit))
                {
                    await PowerCmd.Apply<TerritorialPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

                if (combatState.Enemies.Any(x => x.Monster is SlitheringStrangler))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is SlitheringStrangler))
                {
                    await PowerCmd.Apply<SuckPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

                if (combatState.Enemies.Any(x => x.Monster is LeafSlimeS || x.Monster is CorpseSlug))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is LeafSlimeS || x.Monster is CorpseSlug))
                {
                    await PowerCmd.Apply<SlipperyPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

                if (combatState.Enemies.Any(x => x.Monster is TwigSlimeS))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is TwigSlimeS))
                {
                    await PowerCmd.Apply<ThornsPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }


                if (combatState.Enemies.Any(x => x.Monster is LeafSlimeM))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is LeafSlimeM))
                {
                    await PowerCmd.Apply<SlipperyPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

                if (combatState.Enemies.Any(x => x.Monster is TwigSlimeM))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is TwigSlimeM))
                {
                    await PowerCmd.Apply<ThornsPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }



            if (combatState.Enemies.Any(x => x.Monster is BruteRubyRaider))
                foreach (Player enemy in combatState.Players)
                {
                    await PowerCmd.Apply<CrackedEarthPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 1m, enemy.Creature, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is AssassinRubyRaider))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is AssassinRubyRaider))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }
            if (combatState.Enemies.Any(x => x.Monster is AxeRubyRaider))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is AxeRubyRaider))
                {
                    await PowerCmd.Apply<HitHardPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }
            if (combatState.Enemies.Any(x => x.Monster is CrossbowRubyRaider))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is CrossbowRubyRaider))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is Vantom))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Vantom))
                    {
                        await PowerCmd.Apply<PainfulStabsPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is Inklet))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Inklet))
                    {
                        await PowerCmd.Apply<BufferPower>(new ThrowingPlayerChoiceContext(), enemy, enemy.Powers.First(x => x is SlipperyPower).Amount, enemy, null);
                        await PowerCmd.Remove(enemy.Powers.First(x => x is SlipperyPower));
                    }

                if (combatState.Enemies.Any(x => x.Monster is LivingFog))
                    foreach (Player enemy in combatState.Players)
                    {
                        await PowerCmd.Apply<FakeDeckPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 1m, enemy.Creature, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is BygoneEffigy))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is BygoneEffigy))
                    {
                        foreach (Creature enemy2 in combatState.GetOpponentsOf(enemy))
                        {
                            WitheringPresencePower witheringPresencePower = (WitheringPresencePower)ModelDb.Power<WitheringPresencePower>().ToMutable();
                            witheringPresencePower.Target = enemy2;
                            await PowerCmd.Apply(new ThrowingPlayerChoiceContext(), witheringPresencePower, enemy, 6m, enemy, null);
                        }
                    }
                if (combatState.Enemies.Any(x => x.Monster is Byrdonis))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Byrdonis))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                }

            //if (combatState.Enemies.Any(x => x.Monster is PhrogParasite))
            //    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is PhrogParasite))
            //    {
            //        await PowerCmd.Apply<NoxiousFumesPower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
            //    }

            if (combatState.Enemies.Any(x => x.Monster is KinFollower || x.Monster is TrackerRubyRaider))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is KinFollower || x.Monster is TrackerRubyRaider))
                    {
                        await PowerCmd.Apply<TrackingPower>(new ThrowingPlayerChoiceContext(), enemy, 25m, enemy, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is KinPriest))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is KinPriest))
                    {
                        await PowerCmd.Apply<PowerInNumbersPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }
                if (combatState.Enemies.Any(x => x.Monster is CeremonialBeast))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is CeremonialBeast))
                    {
                        await PowerCmd.Apply<UnscrewPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }
            #endregion
            #region Act 1b
            if (combatState.Enemies.Any(x => x.Monster is SludgeSpinner))
                    foreach (Player enemy in combatState.Players)
                    {
                        await PowerCmd.Apply<WetPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 5m, enemy.Creature, null);
                    }
                if (combatState.Enemies.Any(x => x.Monster is Seapunk))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Seapunk))
                    {
                        await PowerCmd.Apply<RemixTangledPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is PhantasmalGardener))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is PhantasmalGardener))
                    {
                        await PowerCmd.Apply<PowerInNumbersPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is TerrorEel))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is TerrorEel))
                    {
                        await PowerCmd.Apply<CrueltyPower>(new ThrowingPlayerChoiceContext(), enemy, 15m, enemy, null);
                    }

            if (combatState.Enemies.Any(x => x.Monster is WaterfallGiant))
            {
                foreach (Player enemy in combatState.Players)
                {
                    await PowerCmd.Apply<WetPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 10m, enemy.Creature, null);
                    await PowerCmd.Apply<CrackedEarthPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 1m, enemy.Creature, null);
                }
            }

            if (combatState.Enemies.Any(x => x.Monster is SoulFysh))
                    foreach (Player enemy in combatState.Players)
                    {
                        await PowerCmd.Apply<WetPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 6m, enemy.Creature, null);
                    }

                if (combatState.Enemies.Any(x => x.Monster is LagavulinMatriarch))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is LagavulinMatriarch))
                    {
                        await PowerCmd.Apply<UnscrewPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                    }


            #endregion

            if (combatState.Enemies.Any(x => x.Monster is Tunneler))
                foreach (Player enemy in combatState.Players)
                {
                    await PowerCmd.Apply<CrackedEarthPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 2m, enemy.Creature, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is BowlbugRock))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is BowlbugRock))
                {
                    await PowerCmd.Apply<HitHardPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is SlumberingBeetle))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is SlumberingBeetle))
                {
                    await PowerCmd.Apply<UnscrewPower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is CalcifiedCultist || x.Monster is DampCultist))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is CalcifiedCultist || x.Monster is DampCultist))
                {
                    await PowerCmd.Apply<HitHardPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is Toadpole || x.Monster is SpinyToad))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Toadpole || x.Monster is SpinyToad))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is HunterKiller))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is HunterKiller))
                {
                    await PowerCmd.Apply<EnvenomPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is Fabricator))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Fabricator))
                {
                    await PowerCmd.Apply<PowerInNumbersPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }

            //if (combatState.Enemies.Any(x => x.Monster is Entomancer))
            //    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Entomancer))
            //    {
            //        await PowerCmd.Apply<RemixArsenalPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
            //    }

            //Evil.
            if (combatState.Enemies.Any(x => x.Monster is Crusher))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Crusher))
                {
                    await PowerCmd.Apply<UnscrewPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                }


            
            if (combatState.Enemies.Any(x => x.Monster is Rocket))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Rocket))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 3m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is DecimillipedeSegment))
                    foreach (Player enemy in combatState.Players)
                    {
                        await PowerCmd.Apply<CrackedEarthPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 3m, enemy.Creature, null);
                    }

            if (combatState.Enemies.Any(x => x.Monster is KnowledgeDemon))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is KnowledgeDemon))
                    {
                        await PowerCmd.Apply<VitalSparkPower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                    //Still need to taint all the cards
                    foreach (Creature item in enemy.CombatState.Allies.ToList())
                    {
                        if (!item.IsPlayer)
                        {
                            continue;
                        }

                        IEnumerable<CardModel> enumerable = item.Player.PlayerCombatState.AllCards.Where((CardModel c) => c.Type == CardType.Skill);
                        foreach (CardModel item2 in enumerable)
                        {
                            await CardCmd.Afflict<Tainted>(item2, 2m);
                        }
                    }
                }
                //TODO: change to unique power that works like anger, but for status
                //if (combatState.Enemies.Any(x => x.Monster is TheInsatiable))
                //    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is TheInsatiable))
                //    {
                //        await PowerCmd.Apply<EnragePower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                //    }

                if (combatState.Enemies.Any(x => x.Monster is Aeonglass))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Aeonglass))
                    {
                        foreach (Creature enemy2 in combatState.GetOpponentsOf(enemy))
                        {
                            RemixCountdownPower countdown = (RemixCountdownPower)ModelDb.Power<RemixCountdownPower>().ToMutable();
                            countdown.Target = enemy2;
                            await PowerCmd.Apply(new ThrowingPlayerChoiceContext(), countdown, enemy, 2m, enemy, null);
                        }
                    }
            if (combatState.Enemies.Any(x => x.Monster is MechaKnight))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is MechaKnight))
                {
                    await PowerCmd.Apply<ArmourVulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is DevotedSculptor))
                foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is DevotedSculptor))
                {
                    await PowerCmd.Apply<UnscrewPower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                }

            if (combatState.Enemies.Any(x => x.Monster is SoulNexus))
                    foreach (Player enemy in combatState.Players)
                    {
                        await PowerCmd.Apply<FakeDeckPower>(new ThrowingPlayerChoiceContext(), enemy.Creature, 1m, enemy.Creature, null);
                    }

                //if (combatState.Enemies.Any(x => x.Monster is Fabricator))
                //    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is Fabricator))
                //    {
                //        await PowerCmd.Apply<PersonalHivePower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                //    }

                if (combatState.Enemies.Any(x => x.Monster is SlimedBerserker))
                    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is SlimedBerserker))
                    {
                        await PowerCmd.Apply<SlipperyPower>(new ThrowingPlayerChoiceContext(), enemy, 3m, enemy, null);
                        foreach (Player frend in combatState.Players)
                        {
                            await PowerCmd.Apply<WetPower>(new ThrowingPlayerChoiceContext(), frend.Creature, 4m, frend.Creature, null);
                        }
                }



                ////Lol. Lmao, even.
                ////superboss moment
                //if (combatState.Enemies.Any(x => x.Monster is FakeMerchantMonster))
                //    foreach (Creature enemy in combatState.Enemies.Where(x => x.Monster is FakeMerchantMonster))
                //    {
                //        await PowerCmd.Apply<StonksPower>(new ThrowingPlayerChoiceContext(), enemy, 1m, enemy, null);
                //        if (RunState.AscensionLevel == 10)
                //    {
                //        await PowerCmd.Apply<IntangiblePower>(new ThrowingPlayerChoiceContext(), enemy, 2m, enemy, null);
                //    }
                //    }

        }

        
    }
}
