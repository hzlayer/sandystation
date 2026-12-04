using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;
using Content.Shared.Mech.Components;
using Robust.Shared.Physics.Events;
using Robust.Shared.Physics.Components;
using Robust.Shared.Maths;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Damage.Prototypes;
using Robust.Shared.Timing;
using System.Numerics;
using Content.Shared._Shitmed.Targeting; // Shitmed Change
using Content.Shared._Shitmed.Damage; // Shitmed Change
using Content.Shared.Mech;
using Content.Shared.Mech.Events;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;

namespace Content.Shared.Mech;




public sealed class WallBumpSystem : EntitySystem
{

    [Dependency]
    private readonly DamageableSystem _damageable = default!;
    [Dependency]
    private readonly IGameTiming _timing = default!;
    [Dependency]
    private readonly IPrototypeManager _proto = default!;
    [Dependency]
    private readonly SharedAudioSystem _audio = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MechWallBumpComponent, StartCollideEvent>(OnStartCollide);
        SubscribeLocalEvent<MechWallBumpComponent, WallBumpActionEvent>(OnWallBumpAction);
    }

    private void OnWallBumpAction(EntityUid uid, MechWallBumpComponent component, WallBumpActionEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;

        component.BumpingEnabled = !component.BumpingEnabled;
    }


    private void OnStartCollide(EntityUid uid, MechWallBumpComponent component, ref StartCollideEvent args)
    {
        if (!TryComp<PhysicsComponent>(uid, out var physics))
            return;

        if (TryComp<OverclockComponent>(uid, out var overclock) && component.ActivateOnOverclock)
        {
            component.BumpingEnabled = overclock.Enabled;
        }


        var velocity = physics.LinearVelocity;

        if (!float.IsFinite(velocity.X) || !float.IsFinite(velocity.Y))
        {
            Logger.Warning(
                $"Wall bump ignored: invalid velocity {velocity} on {ToPrettyString(uid)}");
            return;
        }

        var speed = velocity.Length();

        if (!float.IsFinite(speed))
            return;

        var other = args.OtherEntity;
        var normal = args.WorldNormal;
       // var points = args.WorldPoint;
        var dot = Vector2.Dot(Vector2.Normalize(velocity), normal);
        var impact = MathF.Max(0f, -dot * speed);
        if (!TryComp<MechWallBumpComponent>(uid, out var comp))
            return;
        if (!TryComp<DamageableComponent>(other, out var damageable))
            return;


        if (!component.BumpingEnabled || impact < component.MinimumBumpSpeed)
            return;


        var excess = MathF.Max(0f, impact - comp.MinimumBumpSpeed);
        var damage = MathF.Min(comp.BumpDamage + excess * 10f, comp.MaxBumpDamage);
        var structural = _proto.Index<DamageTypePrototype>("Structural");

        var now = _timing.CurTime;
        if (now < comp.NextBumpTime)
            return;

        var appliedDamage = new DamageSpecifier(structural, damage);
        _damageable.TryChangeDamage(other, appliedDamage, ignoreResistances: true, origin: uid);
        comp.NextBumpTime = now + comp.BumpCooldown;
        _audio.PlayPvs(new SoundCollectionSpecifier("MetalThud"), uid);

    }
}
