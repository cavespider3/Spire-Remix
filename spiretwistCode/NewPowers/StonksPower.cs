using BaseLib.Abstracts;
using BaseLib.Audio;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Afflictions;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using spiretwist.spiretwistCode.Monsters;
using spiretwist.spiretwistCode.Vfx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spiretwist.spiretwistCode.NewPowers
{
    public class StonksPower : CustomPowerModel
    {
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerType Type => PowerType.Buff;

        public override string? CustomPackedIconPath => "res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-stonks_power.tres";
        public override string? CustomBigIconPath => "res://spiretwist/images/powers/spiretwist-stonks_power.png";

        public StolenRelicWheelVfx? wheelofDoom;

        protected override IEnumerable<DynamicVar> CanonicalVars => [(new DynamicVar("Phase2", 0m)), (new DynamicVar("MoneyPower", 0m))];

        public bool Phase2Mode => base.DynamicVars["Phase2"].IntValue > 0;
        public bool PrepForPhase2 = false;

        public override bool ShouldScaleInMultiplayer => true;

        public AutoModAudio audio = new("res://spiretwist/banks/");
        public AudioStreamPlayer a;
        public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
        {
            if (applier.Monster is not FakeMerchantMonster && applier.Monster is not RemixFakeMerchantMonster) return;

            await Cmd.Wait(0.5f);
            a = audio.PlayMusic("1415600_WELL-MET.wav", 0.2f, 0.5f);
           
            MainFile.Logger.Info("Spawning Wheel of Doom and dispair");
            wheelofDoom = new StolenRelicWheelVfx();
            wheelofDoom.merchantMonster = applier;
            NCombatRoom.Instance?.BackCombatVfxContainer.CallDeferred(Node.MethodName.AddChild, wheelofDoom);
            //applier.GetCreatureNode()!.AddChild(wheelofDoom);
            MainFile.Logger.Info("!!!Spawning Wheel of Doom and dispair!!!");
            //await CreatureCmd.GainMaxHp(Owner, Owner.MaxHp * 2m);
            //foreach (RelicModel relicEntry in FakeMerchant._inventoryRelics)
            //{
            //    await Cmd.Wait(0.05f);
            //    StolenRelicWheelVfx.RelicWheelSpoke relic = new(relicEntry,wheelofDoom);
            //    wheelofDoom.relics.Add(relic);
            //    wheelofDoom.AddChild(relic);
            //    SignalAwaiter signalAwaiter = relic.ToSignal(relic, StolenRelicWheelVfx.RelicWheelSpoke.SignalName.RelicLockedIn);
            //    await signalAwaiter;
            //    await UponStealingItem(new ThrowingPlayerChoiceContext(), relicEntry);
            //}
        }
        public override bool ShouldCreatureBeRemovedFromCombatAfterDeath(Creature creature) => Phase2Mode;
        public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if (target != Owner) return;
            if (Owner.Monster is not FakeMerchantMonster && Owner.Monster is not RemixFakeMerchantMonster) return;
            if (target == base.Owner && result.UnblockedDamage > 0 && !Phase2Mode && target.CurrentHp <= base.Owner.MaxHp / 2)
            {
                this.DynamicVars["Phase2"].BaseValue = (target.CurrentHp <= base.Owner.MaxHp / 2) ? 1m : 0m;
                await CreatureCmd.Stun(base.Owner, ((RemixFakeMerchantMonster)base.Owner.Monster).SuperAngryState.StateId);
                await PowerCmd.Apply<IntangiblePower>(choiceContext, Owner, 2m, Owner, null);
                a.FadeOut(1f);
                PrepForPhase2 = true;

            }
        }
        public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
        {
            if(wheelofDoom.relics.Any(x => x.StolenRelic is MercuryHourglass) && side == CombatSide.Player)
            {
                await CreatureCmd.Damage(choiceContext, participants, 3m, ValueProp.Unpowered, null);
            }
            if (side == CombatSide.Enemy && PrepForPhase2)
            {
                a = audio.PlayMusic("1415600_WELL-MET-3.wav", 0.2f, 0.5f);
                PrepForPhase2 = false;
            }
        }
        public override async Task AfterCreatureAddedToCombat(Creature creature)
        {
            if (creature is InfestedPrism)
            {
                foreach (Creature item in creature.CombatState.Allies.ToList())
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

        }

        public override async Task BeforeDeath(Creature creature)
        {
            if(creature is InfestedPrism)
            {
                foreach (Creature item in creature.CombatState.Allies.ToList())
                {
                    if (!item.IsPlayer)
                    {
                        continue;
                    }

                    IEnumerable<CardModel> enumerable = item.Player.PlayerCombatState.AllCards.Where((CardModel c) => c.Type == CardType.Skill);
                    foreach (CardModel item2 in enumerable)
                    {
                        CardCmd.ClearAffliction(item2);
                    }
                }
            }
            if (creature != Owner) return;
            if (Owner.Monster is not FakeMerchantMonster && Owner.Monster is not RemixFakeMerchantMonster) return;
            a.Stop();
            foreach (var item in wheelofDoom.relics)
            {
                await Cmd.Wait(0.05f);
                if (item.RelicOwner is not null){
                    await RelicCmd.Obtain(item.StolenRelic, item.RelicOwner);
                }
            }
            wheelofDoom.QueueFreeSafely();
        }

        public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
        {
            if (Owner.Monster is not FakeMerchantMonster && Owner.Monster is not RemixFakeMerchantMonster) return;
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

                if (item.Any((DamageResult r) => r.UnblockedDamage > 0))
                {
                    foreach (DamageResult hit in item.Where((DamageResult r) => r.UnblockedDamage > 0))
                    {
                        if (hit.Receiver.IsPlayer && hit.Receiver.Player.Relics.Any(x => StolenRelicWheelVfx.CanIStealRelic(x)))
                        {
                            RelicModel target = hit.Receiver.Player.RunState.Rng.CombatCardSelection.NextItem(hit.Receiver.Player.Relics.Where(x => StolenRelicWheelVfx.CanIStealRelic(x)));
                            StolenRelicWheelVfx.RelicWheelSpoke relic = new(target, wheelofDoom);
                            wheelofDoom.relics.Add(relic);
                            wheelofDoom.AddChild(relic);
                            SignalAwaiter signalAwaiter = relic.ToSignal(relic, StolenRelicWheelVfx.RelicWheelSpoke.SignalName.RelicLockedIn);
                            await signalAwaiter;
                            await UponStealingItem(choiceContext, target);
                            
                        }
                        num++;
                    }

                }
                if (num > 1) break;
            }

        }

        public async Task UponStealingItem(PlayerChoiceContext choiceContext, RelicModel relic)
        {
            if (Owner.Monster is not FakeMerchantMonster && Owner.Monster is not RemixFakeMerchantMonster) return;
            if (Owner.Monster is RemixFakeMerchantMonster monster)
            {
                monster.StoleRelic = true;
            }
            switch (relic)
            {
                case FakeMango _:
                    await CreatureCmd.GainMaxHp(Owner, 30m);
                    break;
                case StoneHumidifier _:
                    await CreatureCmd.GainMaxHp(Owner, 5m);
                    break;
                case FakeLeesWaffle _:
                    await CreatureCmd.GainMaxHp(Owner, Owner.MaxHp / 10);
                    break;
                case FakeStrikeDummy _:
                case ToastyMittens _:
                case Vajra _:
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 1m, Owner, null);
                    break;
                case FakeAnchor _:
                    await CreatureCmd.GainBlock(Owner, 4m, ValueProp.Unpowered, null);
                    break;
                case Gorget _:
                    await PowerCmd.Apply<PlatingPower>(choiceContext, Owner, 4m, Owner, null);
                    break;
                case HornCleat _:
                    await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, Owner, 14m, Owner, null);
                    break;
                case Anchor _:
                    await CreatureCmd.GainBlock(Owner, 10m, ValueProp.Unpowered, null);
                    break;
                case BagOfMarbles _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<VulnerablePower>(choiceContext, theif.Creature, 1m, Owner, null);
                    }
                    break;
                case BloodVial _:
                    await CreatureCmd.Heal(Owner, 2m);
                    break;
                case FakeBloodVial _:
                    await CreatureCmd.Heal(Owner, 10m);
                    break;
                case BookOfFiveRings _:
                    if (wheelofDoom.relics.Count >= 5)
                        await CreatureCmd.Heal(Owner, 20m * Math.Floor(wheelofDoom.relics.Count / 5m));
                    break;
                case BronzeScales _:
                    await PowerCmd.Apply<ThornsPower>(choiceContext, Owner, 3m, Owner, null);
                    break;
                case FestivePopper _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await CreatureCmd.Damage(choiceContext, theif.Creature, 9m, ValueProp.Unpowered, null);
                    }
                    break;
                case OddlySmoothStone _:
                    await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, 1m, Owner, null);
                    break;
                case RedMask _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<WeakPower>(choiceContext, theif.Creature, 1m, Owner, null);
                    }
                    break;
                case TormentousCollar _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<WeakPower>(choiceContext, theif.Creature, 2m, Owner, null);
                    }
                    break;
                case Strawberry _:
                    await CreatureCmd.GainMaxHp(Owner, 7m);
                    break;
                case Pear _:
                    await CreatureCmd.GainMaxHp(Owner, 10m);
                    break;
                case StrikeDummy _:
                case SwordOfJade _:
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 3m, Owner, null);
                    break;
                case FencingManual _:
                    await PowerCmd.Apply<VigorPower>(choiceContext, Owner, 5m, Owner, null);
                    break;
                case ExerciseMat _:
                    await PowerCmd.Apply<StretchPower>(choiceContext, Owner, 6m, Owner, null);
                    break;
                case Akabeko _:
                    await PowerCmd.Apply<VigorPower>(choiceContext, Owner, 4m, Owner, null);
                    break;
                case MiniatureCannon _:
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 3m, Owner, null);
                    break;
                case Pantograph _:
                    await CreatureCmd.Heal(Owner, 25m);
                    break;
                case PenNib _:
                case TriBoomerang _:
                case DollysMirror _:
                    await PowerCmd.Apply<DoubleDamagePower>(choiceContext, Owner, 2m, Owner, null);
                    break;
                case Permafrost _:
                    await CreatureCmd.GainBlock(Owner, 7m, ValueProp.Unpowered, null);
                    break;
                case Planisphere _:
                    await CreatureCmd.Heal(Owner, 5m);
                    break;
                case SparklingRouge _:
                case RainbowRing _:
                    await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, 1m, Owner, null);
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 1m, Owner, null);
                    break;
                case PaperPhrog _:
                    await PowerCmd.Apply<CrueltyPower>(choiceContext, Owner, 25m, Owner, null);
                    break;
                case TwistedFunnel _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<PoisonPower>(choiceContext, theif.Creature, 4m, Owner, null);
                    }
                    break;
                case BeatingRemnant _:
                    await PowerCmd.Apply<HardenedShellPower>(choiceContext, Owner, Owner.MaxHp / 5, Owner, null);
                    break;
                case CaptainsWheel _:
                    await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, Owner, 18, Owner, null);
                    break;
                case Girya girya:
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, girya.TimesLifted, Owner, null);
                    break;
                case Mango _:
                    await CreatureCmd.GainMaxHp(Owner, 14m);
                    break;
                case NutritiousOyster _:
                    await CreatureCmd.GainMaxHp(Owner, 11m);
                    break;
                case PrecariousShears _:
                    await CreatureCmd.Damage(choiceContext, Owner, 16m, ValueProp.Unpowered, null);
                    break;
                case LoomingFruit _:
                    await CreatureCmd.GainMaxHp(Owner, 31m);
                    break;
                case Sai _:
                    await CreatureCmd.GainBlock(Owner, 7m, ValueProp.Unpowered, null);
                    break;
                case PreservedFog _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<FakeDeckPower>(choiceContext, theif.Creature, 1m, Owner, null);
                    }
                    break;
                case PhilosophersStone _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<StrengthPower>(choiceContext, theif.Creature, 1m, Owner, null);
                    }
                    break;
                case SereTalon _:
                    await CreatureCmd.LoseMaxHp(choiceContext,Owner, 9m,null);
                    break;
                case BeltBuckle _:
                    //await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, 2m, Owner, null);
                    break;
                case LeesWaffle _:
                    await CreatureCmd.GainMaxHp(Owner,7m);
                    await CreatureCmd.Heal(Owner,Owner.MaxHp / 4);
                    break;
                case Kifuda _:
                    await PowerCmd.Apply<PlatingPower>(choiceContext, Owner, 3m, Owner, null);
                    break;
                case BigMushroom _:
                    await CreatureCmd.GainMaxHp(Owner, 20m);
                    await PowerCmd.Apply<SlowPower>(choiceContext, Owner, 0m, Owner, null);
                    break;
                case Brimstone _:
                    foreach (Player theif in Owner.CombatState.Players)
                    {
                        await PowerCmd.Apply<StrengthPower>(choiceContext, theif.Creature, 1m, Owner, null);
                    }
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 1m, Owner, null);
                    break;
                case JuzuBracelet:
                case MegaCrit.Sts2.Core.Models.Relics.Wuppy:
                case MegaCrit.Sts2.Core.Models.Relics.PaelsLegion:
                case VitruvianMinion:
                case FurCoat:
                    if (Phase2Mode) 
                        await CreatureCmd.Stun(base.Owner, ((RemixFakeMerchantMonster)base.Owner.Monster).BackupNowState.BranchId);
                    else
                        await CreatureCmd.Stun(base.Owner, ((RemixFakeMerchantMonster)base.Owner.Monster).BackupNowState2.BranchId);
                    break;
                default:
                    break;
            }
            
        }

    }
}