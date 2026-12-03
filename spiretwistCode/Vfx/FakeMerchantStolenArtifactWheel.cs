using Godot;
using Godot.NativeInterop;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Ui;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.TestSupport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace spiretwist.spiretwistCode.Vfx
{
    public partial class StolenRelicWheelVfx : Node2D
    {


        public partial class RelicWheelSpoke : Sprite2D
        {
            [Signal]
            public delegate void RelicLockedInEventHandler();

            public RelicLockedInEventHandler RelicReachedDestination;
            /// <summary>
            /// The owner of this relic, unless it wasn't bought
            /// </summary>
            public Player? RelicOwner;

            /// <summary>
            /// The relic that takes up that spot
            /// </summary>
            public RelicModel? StolenRelic;
            
            
            public Vector2 GoalPos;

            public Vector2 Velocity = Vector2.Zero;

            public float AngularVelocity = 0f;

            public bool GravityEnabled = false;

            public bool Locked = false;

            public float FallingTime;

            public StolenRelicWheelVfx Wheel;

            public RelicWheelSpoke(RelicModel item, StolenRelicWheelVfx wheelVfx)
            {
                Texture = item!.Icon;
                if (!item.IsCanonical) { RelicOwner = item.Owner; }
                StolenRelic = item;
                Wheel = wheelVfx;
               
                Scale = Vector2.One / 1.75f;
                if (RelicOwner is not null)
                {
                    MainFile.Logger.Info("Spawning Stolen " + item.Title + " at player.");
                    GlobalPosition = item.Owner.Creature.GetCreatureNode().GlobalPosition;
                    Velocity = Vector2.FromAngle(Rng.Chaotic.NextFloat(-MathF.Tau, MathF.Tau)) * 2000f;
                }
                else
                {
                    MainFile.Logger.Info("Spawning Stolen " + item.Title + " at Merchant???.");
                    GlobalPosition = Wheel.merchantMonster.Monster.Creature.GetCreatureNode().GlobalPosition;
                    Velocity = Vector2.FromAngle(Rng.Chaotic.NextFloat(-MathF.Tau, MathF.Tau)) * 2000f;    
                }
                if (RelicOwner is not null && !StolenRelic.IsCanonical)
                {
                    TaskHelper.RunSafely(this.steal(item));
                }
            }
            public async Task steal(RelicModel item)
            {
                await RelicCmd.Remove(item);
 
            }

            public override void _Ready()
            {
       
               
            }

            public override void _Process(double delta)
            {
                if (this.IsQueuedForDeletion()) return;

                float _delta = (float)delta;
                if (!Locked)
                {
                    GlobalPosition = GlobalPosition.MoveToward(GoalPos, _delta);
                    GlobalPosition += Velocity * _delta;
                    Velocity += GlobalPosition.DirectionTo(GoalPos) * 1000f * _delta * GlobalPosition.DistanceTo(GoalPos) * 3f;
                    Velocity = Velocity.Normalized() * MathF.Min(2000f, Velocity.Length()); 
                    Locked = GlobalPosition.DistanceTo(GoalPos) < 128f;
                    EmitSignal(SignalName.RelicLockedIn);
                }
                else if (!GravityEnabled)
                {
                    GlobalPosition = GlobalPosition.MoveToward(GoalPos,_delta * GlobalPosition.DistanceTo(GoalPos) * 6f);
                    Velocity = Vector2.Zero;
                }
                else if (FallingTime <= 0)
                    Velocity = Vector2.FromAngle(Rng.Chaotic.NextFloat(-1f, 1f)*Mathf.Tau) * Rng.Chaotic.NextFloat(30f, 100f) * 3f;
                else
                {
                    Velocity += NDamageNumVfx._gravity * _delta;
                    GlobalPosition += Velocity * _delta;
                    if(FallingTime >= 2f)
                    {
                        this.QueueFreeSafely();
                        return;
                    }
                }

                if (GravityEnabled)
                    { FallingTime += _delta;
                }
            }
         
        }

        /// <summary>
        /// the relics the fake merchant can steal. this bypasses automatic checks
        /// </summary>
        public static List<RelicModel> WhitelistedStealableRelics = [
            ModelDb.Relic<LoomingFruit>(), // Sorry Nonupeipe
            ModelDb.Relic<DelicateFrond>(), // Sorry Nonupeipe
            ModelDb.Relic<DiamondDiadem>(), // Sorry Nonupeipe
            ModelDb.Relic<FurCoat>(), // Sorry Nonupeipe
            ModelDb.Relic<SignetRing>(), // Sorry Nonupeipe (and the player, holy shit, that's a lot of gold)
            ModelDb.Relic<NutritiousOyster>(), // Sorry Neow
            ModelDb.Relic<SealOfGold>(), // Funny
            ModelDb.Relic<SilkenTress>(), // Funny
            ModelDb.Relic<ToastyMittens>(), // Sorry Tezcatara
            ModelDb.Relic<Sai>(), // Sorry Tanx
            ModelDb.Relic<SereTalon>(), // Funny
            ModelDb.Relic<WhisperingEarring>(), // Funny
            ModelDb.Relic<Ectoplasm>(), // REALLY FUNNY
            ModelDb.Relic<PhilosophersStone>(), //Funny
            ModelDb.Relic<RunicPyramid>(), //Sorry Darv
            ModelDb.Relic<Sozu>(), //Funny
            ModelDb.Relic<VelvetChoker>(), //Sorry Darv?
            ModelDb.Relic<StoneHumidifier>(), //Sorry Neow
            ModelDb.Relic<MegaCrit.Sts2.Core.Models.Relics.Wuppy>(), //Sorry Wuppy (this does not call wuppy in as back up, but rather a random monster)

            ModelDb.Relic<Mango>(), 
            ModelDb.Relic<LeesWaffle>(),
            ModelDb.Relic<FakeMango>(), 
            ModelDb.Relic<FakeLeesWaffle>(), 
            ModelDb.Relic<OldCoin>(), 
            ModelDb.Relic<Pear>(),
            ModelDb.Relic<Strawberry>(), 
            ];

        /// <summary>
        /// the relics the fake merchant cannot steal. this bypasses automatic checks
        /// </summary>
        public static List<RelicModel> BlacklistedStealableRelics = [
            //Shop
            ModelDb.Relic<Bread>(),
            ModelDb.Relic<DingyRug>(),
            ModelDb.Relic<DollysMirror>(),
            ModelDb.Relic<GnarledHammer>(),
            ModelDb.Relic<Kifuda>(),
            ModelDb.Relic<LavaLamp>(),
            ModelDb.Relic<MiniatureTent>(),
            ModelDb.Relic<Orrery>(),
            ModelDb.Relic<RoyalStamp>(),
            ModelDb.Relic<ScreamingFlagon>(),
            ModelDb.Relic<NinjaScroll>(),
            ModelDb.Relic<RunicCapacitor>(),
            ModelDb.Relic<BizarreLamp>(),
            //Event
            ModelDb.Relic<MegaCrit.Sts2.Core.Models.Relics.Byrdpip>(),
            ModelDb.Relic<Byrdine>(),
            ModelDb.Relic<FresnelLens>(),
            ModelDb.Relic<ChosenCheese>(),
            ModelDb.Relic<BoneTea>(),
            ModelDb.Relic<EmberTea>(),
            ModelDb.Relic<TeaOfDiscourtesy>(),
            ModelDb.Relic<SwordOfStone>(),
            ModelDb.Relic<DarkstonePeriapt>(),
            ModelDb.Relic<DreamCatcher>(),
            ModelDb.Relic<HistoryCourse>(),
            //Rare
            ModelDb.Relic<Bellows>(),
            ModelDb.Relic<CloakClasp>(),
            ModelDb.Relic<GamblingChip>(),
            ModelDb.Relic<PrayerWheel>(),
            ModelDb.Relic<Shuriken>(),
            ModelDb.Relic<Shovel>(),
            ModelDb.Relic<TheCourier>(),
            ModelDb.Relic<WhiteBeastStatue>(),
            ModelDb.Relic<WhiteStar>(),
            ModelDb.Relic<BlackStar>(),
            ModelDb.Relic<PowerCell>(),
            ModelDb.Relic<OrangeDough>(),
            ModelDb.Relic<BigHat>(),
            
            //Uncommon / Common
            ModelDb.Relic<EternalFeather>(),
            ModelDb.Relic<LastingCandy>(),
            ModelDb.Relic<Planisphere>(),
            ModelDb.Relic<StoneCracker>(),
            ModelDb.Relic<FuneraryMask>(),
            ModelDb.Relic<SymbioticVirus>(),
            ModelDb.Relic<Ocarina>(),
            ModelDb.Relic<BagOfPreparation>(),
            ModelDb.Relic<CentennialPuzzle>(),
            ModelDb.Relic<Lantern>(),
            ModelDb.Relic<VenerableTeaSet>(),

            ];

        public static bool CanIStealRelic(RelicModel model)
        {
            if (WhitelistedStealableRelics.Contains(model)) return true;
            if (BlacklistedStealableRelics.Contains(model)) return false;
            if (model.Rarity == MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Starter || model.Rarity == MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Ancient || model.SpawnsPets) return false;
            if (model.HasUponPickupEffect) return false;
            if (model.IsCanonical)
            {

            } else if (model.Owner is not null) {
                return !model.IsMelted && model.Status != MegaCrit.Sts2.Core.Entities.Relics.RelicStatus.Disabled;
            }

            return true;     
        }

        public Creature? merchantMonster;

        public List<RelicWheelSpoke> relics = new List<RelicWheelSpoke>();

        const int MAX_RELIC_CAPACITY = 16;

        float animTimer = 0.0f;

        public override void _Process(double delta) {
            if (merchantMonster is null) return;
           
            animTimer += (float)delta / 4f;
            int i = 0;
            int j = relics.Count;
            int k = 0;
            int max_radial = 12;
            foreach (RelicWheelSpoke node in relics)
            {
                node.GoalPos = merchantMonster.GetCreatureNode().VfxSpawnPosition + Vector2.FromAngle(MathF.Tau / MathF.Min(max_radial,j) * i + animTimer * MathF.PI * (MathF.Floor(k) % 2 == 1 ? -1f : 1f )) * (200f + k * 80f);
                i += 1;
                if (i == max_radial)
                {
                    j -= max_radial;
                    i = 0;
                    k += 1;
                }
            }
        }

    

    }
}
