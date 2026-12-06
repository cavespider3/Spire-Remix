
using BaseLib;
using BaseLib.Abstracts;
using BaseLib.Audio;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Encounters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves;
using spiretwist.spiretwistCode.Monsters;
using System.Collections.Generic;

namespace spiretwist.spiretwistCode.Encounters;

public class SuperMerchantRemixEncounter : CustomEncounterModel
{
    public override bool IsValidForAct(ActModel act) {
        return act is Glory;
    }

    public const string _merchantSlot = "merchant";

    public SuperMerchantRemixEncounter() : base(RoomType.Unassigned,true)
    {
    }

    protected override string ScenePath => "res://spiretwist/scenes/encounters/global/fake_merchant_r10_finale.tscn";
    public override string CustomBgm => "event:/spiretwist/music/wellmet1";
    public override string? CustomRunHistoryIconPath =>"res://spiretwist/images/powers/spiretwist-stonks_power.png";
    public override string? CustomRunHistoryIconOutlinePath =>"res://spiretwist/images/powers/spiretwist-stonks_power.png";

    public override RoomType RoomType => RoomType.Boss;

    public override bool HasScene => true;

    protected override bool HasCustomBackground => false;

    public override IReadOnlyList<string> Slots => ["second", "first", "merchant"];

    public override IEnumerable<MonsterModel> AllPossibleMonsters => [
        ModelDb.Monster<RemixFakeMerchantMonster>(),
        ModelDb.Monster<ScrollOfBiting>(),
        ModelDb.Monster<InfestedPrism>(),
        ModelDb.Monster<BowlbugRock>(),
        ModelDb.Monster<Exoskeleton>(),
        ModelDb.Monster<VineShambler>(),
        ModelDb.Monster<SlitheringStrangler>(),
        ModelDb.Monster<Inklet>(),
        ModelDb.Monster<Toadpole>(),

    ];

    public override int MinGoldReward => 300;
    public override float GetCameraScaling()
    {
        return 0.89f;
    }

    public override int MaxGoldReward => 300;

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return [(ModelDb.Monster<RemixFakeMerchantMonster>().ToMutable(), "merchant")];
    }
}