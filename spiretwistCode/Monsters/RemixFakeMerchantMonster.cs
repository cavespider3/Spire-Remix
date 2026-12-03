using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Runs.History;
using spiretwist.spiretwistCode.NewPowers;
using spiretwist.spiretwistCode.Vfx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MegaCrit.Sts2.Core.Entities.Multiplayer.NetFullCombatState;

namespace spiretwist.spiretwistCode.Monsters
{
    /// <summary>
    /// I turned this joke encounter into a superboss... I thought it would be funny.
    /// This is pretty much the same exact class as the original, but with a remixed( :3 ) move pool and pattern (and buffed stats)
    /// You encounter this idiot at the end of A10/Dread Remix (labeled as R10), replacing the 2nd boss of act 3
    /// </summary>
    public class RemixFakeMerchantMonster : CustomMonsterModel
    {
        public const string _spewCoinsTrigger = "spew";

        public const string _throwRelicTrigger = "throw";

        public const int _spewCoinsDamage = 2;

        public const int _spewCoinsRepeat = 8;

        public const string _attackMultiTrigger = "attack_multi";

        public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 512, 486);

        public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 512, 486);

        public int SwipeDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 15, 13);

        public int ThrowRelicDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 9);

        public override DamageSfxType TakeDamageSfxType => DamageSfxType.Slime;

        public override string DeathSfx => "event:/sfx/npcs/reverse_merchant/reverse_merchant_die";

        public override string? CustomVisualPath => "res://scenes/creature_visuals/fake_merchant_monster.tscn";

        
        public override string HurtSfx => "event:/sfx/npcs/reverse_merchant/reverse_merchant_hurt";

        public List<RelicModel> MissedRelics = new List<RelicModel>();

        public bool juzuMode = false;

        public bool StoleRelic = false;


        /// <summary>
        /// it too, can throw potions at you
        /// </summary>
        public List<PotionModel> Potions = new List<PotionModel>();

        public static readonly HashSet<MonsterModel> summonlist = new HashSet<MonsterModel>
        {
        ModelDb.Monster<ScrollOfBiting>(),
        ModelDb.Monster<InfestedPrism>(),
        ModelDb.Monster<BowlbugRock>(),
        ModelDb.Monster<Exoskeleton>(),
        ModelDb.Monster<VineShambler>(),
        ModelDb.Monster<SlitheringStrangler>(),
        ModelDb.Monster<Inklet>(),
        ModelDb.Monster<Toadpole>(),
        };

        public class PotionSkill
        {
            public bool useOnSelf = false;
            public PotionModel? potion;
            public int maxUses = -1;
            public PotionSkill(PotionModel? potion, bool useOnSelf = false, int maxUses = -1)
            {
                this.useOnSelf = useOnSelf;
                this.potion = potion;
                this.maxUses = maxUses;
            }
        }
        /// <summary>
        /// The potions the Remixed Fake Merchant can use in battle (the fucker also will only use potions if you have at least one avaliable slot)
        /// </summary>
        public List<PotionSkill> potionUseTable = new List<PotionSkill>()
        {
            new(ModelDb.Potion<WeakPotion>()),
            new(ModelDb.Potion<VulnerablePotion>()),
            new(ModelDb.Potion<PotionOfBinding>()),
            new(ModelDb.Potion<DexterityPotion>(),true,1),
            new(ModelDb.Potion<StrengthPotion>(),true,1),
            new(ModelDb.Potion<BlockPotion>(),true,3),
            new(ModelDb.Potion<FlexPotion>(),true,2),
            new(ModelDb.Potion<SpeedPotion>(),true,2),
            new(ModelDb.Potion<PoisonPotion>(),true,1),
            new(ModelDb.Potion<BloodPotion>(),true,1),
            new(ModelDb.Potion<FyshOil>(),true,1),
            new(ModelDb.Potion<HeartOfIron>(),true,1),
            new(ModelDb.Potion<LiquidBronze>(),true,1),

        };

        public MoveState _superangrystate;
        public MoveState SuperAngryState
        {
            get
            {
                return _superangrystate;
            }
            set
            {
                AssertMutable();
                _superangrystate = value;
            }
        }

        public ConditionalBranchState _backupNowState;
        public ConditionalBranchState BackupNowState
        {
            get
            {
                return _backupNowState;
            }
            set
            {
                AssertMutable();
                _backupNowState = value;
            }
        }


        public bool CanSummon => base.CombatState.GetTeammatesOf(base.Creature).Count((Creature c) => c.IsAlive) < 3;

        public override async Task AfterAddedToRoom()
        {
            await base.AfterAddedToRoom();
            await PowerCmd.Apply<StonksPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);

            foreach (Player player in RunManager.Instance.State.Players)
            {
                foreach (var item in player.DiscoveredRelics.Where(x => StolenRelicWheelVfx.CanIStealRelic(ModelDb.GetById<RelicModel>(x)) && !player.Relics.Contains(ModelDb.GetById<RelicModel>(x))))
                {
                    //Dupes get added in dread :)
                    if (!MissedRelics.Contains(ModelDb.GetById<RelicModel>(item)) || player.RunState.GameMode == GameMode.Dread)
                        MissedRelics.Add(ModelDb.GetById<RelicModel>(item));
                }
            }
            if (MissedRelics.Count <= 0)
            {
                MainFile.Logger.Warn("PULLING FROM LIST INSTEAD");
                foreach (var item in ModelDb.AllRelics)
                {
                    if (StolenRelicWheelVfx.CanIStealRelic(item)) MissedRelics.Add(item);
                }

            }
        }

        protected override MonsterMoveStateMachine GenerateMoveStateMachine()
        {
            /* Pattern: 
             * Phase 1: Gain Relic -> Swipe -> Potion 
             * Loop -> Spew / relic throw / Swipe (pick 2) -> 
             * If failed to steal relic -> Passive Relic ->
             * Else -> Potion -> Loop
             * If Cycle 2 -> summon backup -> Enrage -> Loop
             * 
             * Phase 2: Summon 2 -> Strong Potion ->
             *
             * Moves:
             * Gain Relic (Intent -> Buff):
             * - Gains a relic from the item pool that was skipped (the quantity depends on player count and if you're playing on A10 or Dread.)
             *
             */
            List<MonsterState> list = new List<MonsterState>();
            MoveState moveState = new MoveState("GAIN_MISSED_RELICS_OPENER_MOVE", OpeningRelicGainMove, new UnknownIntent());
            MoveState moveState2 = new MoveState("GAIN_MISSED_RELICS_PASSIVE_MOVE", PassiveRelicGainMove, new UnknownIntent());
            BackupNowState = new("RELIC_BACKUP_MOVE");
            SuperAngryState = new MoveState("ENRAGE_MORE_MOVE", RecruitBackupButAngry, new UnknownIntent(), new HealIntent());
            MoveState moveState3 = new MoveState("RECRUIT_MOVE", RecruitBackup, new SummonIntent());
            MoveState moveState3a = new MoveState("RECRUIT_RELIC_MOVE", RecruitBackup, new SummonIntent());

            MoveState moveState4 = new MoveState("POTION_THROW_MOVE", PotionKarmaMove, new DebuffIntent());
            MoveState moveState4a = new MoveState("POTION_THROW_MOVE_FIRST", PotionKarmaMove, new DebuffIntent());

            MoveState moveState5 = new MoveState("SWIPE_MOVE", SwipeMove, new SingleAttackIntent(SwipeDamage));
            MoveState moveState5a = new MoveState("SWIPE_MOVE_FIRST", SwipeMove, new SingleAttackIntent(SwipeDamage));
            MoveState moveState6 = new MoveState("SPEW_COINS_MOVE", SpewCoinsMove, new MultiAttackIntent(2, 8));
            MoveState moveState7 = new MoveState("THROW_RELIC_MOVE", ThrowRelicMove, new SingleAttackIntent(ThrowRelicDamage), new DebuffIntent());
            MoveState moveState8 = new MoveState("ENRAGE_MOVE", EnrageMove, new BuffIntent());

            ConditionalBranchState phase1loop1 = new("phase_1_cycle_1_loop");
            phase1loop1.AddState(moveState4, () => StoleRelic);
            phase1loop1.AddState(moveState2, () => !StoleRelic);

            ConditionalBranchState callingcard = new("phase1_spawn");
            callingcard.AddState(moveState3, () => CanSummon);
            callingcard.AddState(moveState4, () => !CanSummon);



            RandomBranchState randomBranchState2 = new RandomBranchState("phase_1_cycle_2");
            randomBranchState2.AddBranch(moveState5, MoveRepeatType.CannotRepeat);
            randomBranchState2.AddBranch(moveState6, MoveRepeatType.CannotRepeat);
            randomBranchState2.AddBranch(moveState7, MoveRepeatType.CannotRepeat);
            randomBranchState2.AddBranch(moveState3, 2, MoveRepeatType.CannotRepeat);


            RandomBranchState randomBranchState = new RandomBranchState("phase_1_cycle_1");
            randomBranchState.AddBranch(moveState5,MoveRepeatType.CannotRepeat);
            randomBranchState.AddBranch(moveState6,MoveRepeatType.CannotRepeat);
            randomBranchState.AddBranch(moveState7,MoveRepeatType.CannotRepeat);
            randomBranchState.AddBranch(phase1loop1,2,MoveRepeatType.CannotRepeat);

            moveState2.FollowUpState = randomBranchState2;
            moveState4.FollowUpState = randomBranchState2;
            moveState3.FollowUpState = moveState8;
            moveState8.FollowUpState = randomBranchState;

            moveState5.FollowUpState = randomBranchState;
            moveState6.FollowUpState = randomBranchState;
            moveState7.FollowUpState = randomBranchState;
            moveState.FollowUpState = moveState5a;
            moveState5a.FollowUpState = moveState4a;
            moveState4a.FollowUpState = randomBranchState;
            BackupNowState.AddState(randomBranchState, () => !CanSummon);
            BackupNowState.AddState(moveState3a, () => CanSummon);
            moveState3a.FollowUpState = randomBranchState;
            SuperAngryState.FollowUpState = BackupNowState;

            list.Add(moveState);
            list.Add(moveState2);
            list.Add(BackupNowState);
            list.Add(SuperAngryState);
            list.Add(moveState3);
            list.Add(moveState3a);
            list.Add(moveState4);
            list.Add(moveState4a);
            list.Add(moveState5);
            list.Add(moveState5a);
            list.Add(moveState6);
            list.Add(moveState7);
            list.Add(moveState8);
            list.Add(phase1loop1);
            list.Add(randomBranchState);
            list.Add(randomBranchState2);
            return new MonsterMoveStateMachine(list, moveState);
        }

        public async Task SwipeMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("SWIPE");
            await DamageCmd.Attack(SwipeDamage).FromMonster(this).WithAttackerAnim("Attack", 0.15f)
                .WithAttackerFx(null, AttackSfx)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(null);
        }

        public async Task SpewCoinsMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("SPEW_COINS");
            await DamageCmd.Attack(2m).FromMonster(this).WithHitCount(8)
                .OnlyPlayAnimOnce()
                .WithAttackerAnim("spew", 0.15f)
                .WithAttackerFx(null, AttackSfx)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(null);
        }

        public async Task ThrowRelicMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("THROW_RELIC");
            await DamageCmd.Attack(ThrowRelicDamage).FromMonster(this).WithAttackerAnim("throw", 0.15f)
                .WithAttackerFx(null, AttackSfx)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(null);
            await PowerCmd.Apply<FrailPower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
        }

        public async Task EnrageMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("ENRAGE");
            await CreatureCmd.TriggerAnim(base.Creature, "Cast", 0.5f);
            await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 2m, base.Creature, null);
        }

        public async Task PotionKarmaMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("ENRAGE");
            foreach (var creature in targets)
            {
                await CreatureCmd.TriggerAnim(base.Creature, "throw", 0.5f);
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(this.Creature);
                Vector2 targetPosition = Vector2.Zero;
                targetPosition = (NCombatRoom.Instance?.GetCreatureNode(creature))?.GetBottomOfHitbox() ?? Vector2.Zero;
                Vector2 sourcePosition = nCreature?.VfxSpawnPosition ?? Vector2.Zero;
                NItemThrowVfx child = NItemThrowVfx.Create(sourcePosition, targetPosition, ModelDb.Potion<WeakPotion>().Image);
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
                await Cmd.Wait(0.5f);
                await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), creature, 3m, base.Creature, null);
            }
            StoleRelic = false;
        }

        public async Task RecruitBackupButAngry(IReadOnlyList<Creature> targets)
        {
            juzuMode = false;
            await CreatureCmd.SetCurrentHp(this.Creature,this.Creature.MaxHp * 0.75m);
            await ShowDialogueForMove("THROW_RELIC");
            await CreatureCmd.TriggerAnim(base.Creature, "Cast", 0.5f);
            

        LoopPower:
            if (base.CombatState.IsLiveCombat())
            {
                List<MonsterModel> items = summonlist.ToList();
                Creature target = await CreatureCmd.Add(base.RunRng.MonsterAi.NextItem(items).ToMutable(), base.CombatState, CombatSide.Enemy, base.CombatState.Encounter.GetNextSlot(base.CombatState));
                await PowerCmd.Apply<MinionPower>(new ThrowingPlayerChoiceContext(), target, 1m, base.Creature, null);
                if (target.MaxHp > 100m)
                    await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), target, target.MaxHp / 1.5m, null);
                if (CanSummon) goto LoopPower;
            }
            await GainMissedRelic(targets, 6);
        }

        public async Task RecruitBackup(IReadOnlyList<Creature> targets)
        {
            juzuMode = false;
            await ShowDialogueForMove("THROW_RELIC");
            await CreatureCmd.TriggerAnim(base.Creature, "Cast", 0.5f);
            if (base.CombatState.IsLiveCombat())
            {
                List<MonsterModel> items = summonlist.ToList();
                Creature target = await CreatureCmd.Add(base.RunRng.MonsterAi.NextItem(items).ToMutable(), base.CombatState, CombatSide.Enemy, base.CombatState.Encounter.GetNextSlot(base.CombatState));
                await PowerCmd.Apply<MinionPower>(new ThrowingPlayerChoiceContext(), target, 1m, base.Creature, null);
                if (target.MaxHp > 100m)
                    await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), target, target.MaxHp / 2, null);
            }
        }

        public async Task OpeningRelicGainMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("ENRAGE");
            await CreatureCmd.TriggerAnim(base.Creature, "Cast", 0.5f);
            await GainMissedRelic(targets, 3);
            StoleRelic = false;
        }

        public async Task PassiveRelicGainMove(IReadOnlyList<Creature> targets)
        {
            await ShowDialogueForMove("ENRAGE");
            await CreatureCmd.TriggerAnim(base.Creature, "Cast", 0.5f);
            await GainMissedRelic(targets, 1);
            StoleRelic = false;
        }

        /// <summary>
        /// Gains relics missed in your run
        /// </summary>
        public async Task GainMissedRelic(IReadOnlyList<Creature> targets,int count)
        {
            if (MissedRelics.Count >= 1)
            {
                var wheelofDoom = ((StonksPower)Creature.Powers.First(x => x is StonksPower)).wheelofDoom;
                for (int i = 0; i < count; i++)
                {
                    RelicModel relic = MegaCrit.Sts2.Core.Random.Rng.Chaotic.NextItem(MissedRelics);
                    await Cmd.Wait(0.05f);
                    StolenRelicWheelVfx.RelicWheelSpoke relic2 = new(relic, wheelofDoom);
                    wheelofDoom.relics.Add(relic2);
                    wheelofDoom.AddChild(relic2);
                    SignalAwaiter signalAwaiter = relic2.ToSignal(relic2, StolenRelicWheelVfx.RelicWheelSpoke.SignalName.RelicLockedIn);
                    await signalAwaiter;
                    await ((StonksPower)Creature.Powers.First(x => x is StonksPower)).UponStealingItem(new ThrowingPlayerChoiceContext(), relic);
                    MissedRelics.Remove(relic);
                }


            }

        }


        public override CreatureAnimator GenerateAnimator(MegaSprite controller)
        {
            AnimState animState = new AnimState("combat_idle_loop", isLooping: true);
            AnimState animState2 = new AnimState("attack");
            AnimState animState3 = new AnimState("attack_multi");
            AnimState animState4 = new AnimState("attack_throw");
            AnimState animState5 = new AnimState("buff");
            AnimState animState6 = new AnimState("hurt");
            AnimState state = new AnimState("die");
            animState2.NextState = animState;
            animState3.NextState = animState;
            animState4.NextState = animState;
            animState5.NextState = animState;
            animState6.NextState = animState;
            CreatureAnimator creatureAnimator = new CreatureAnimator(animState, controller);
            creatureAnimator.AddAnyState("Dead", state);
            creatureAnimator.AddAnyState("Hit", animState6);
            creatureAnimator.AddAnyState("Attack", animState2);
            creatureAnimator.AddAnyState("spew", animState3);
            creatureAnimator.AddAnyState("throw", animState4);
            creatureAnimator.AddAnyState("Cast", animState5);
            return creatureAnimator;
        }

        public async Task ShowDialogueForMove(string moveId)
        {
            LocString locString = MegaCrit.Sts2.Core.Random.Rng.Chaotic.NextItem(GetLinesForMove(moveId));
            if (locString != null)
            {
                TalkCmd.Play(locString, base.Creature, VfxColor.Blue);
                await Cmd.Wait(0.5f);
            }
        }

        public IEnumerable<LocString> GetLinesForMove(string moveId)
        {
            LocTable table = LocManager.Instance.GetTable("monsters");
            return table.GetLocStringsWithPrefix(base.Id.Entry + ".moves." + moveId + ".speakLine");
        }

    }
}
