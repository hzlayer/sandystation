using Content.Shared.Movement.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Mech.Components;
using Robust.Shared.GameObjects;
using Content.Shared.Mech.Events;
using Content.Shared.Movement.Components;
using Content.Shared.Mech.EntitySystems;
using Content.Goobstation.Maths.FixedPoint;
using Robust.Shared.Physics.Components;

namespace Content.Shared.Mech;

public sealed class OverclockSystem : EntitySystem
{
    [Dependency]
    private readonly SharedMechSystem _mechSystem = default!;

    [Dependency]
    private readonly MovementSpeedModifierSystem _movementSpeed = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<OverclockComponent, OverclockActionEvent>(OnOverclockAction);
        SubscribeLocalEvent<OverclockComponent, RefreshMovementSpeedModifiersEvent>(OnRefreshMovementSpeedModifiers);
    }

    private void OnRefreshMovementSpeedModifiers(EntityUid uid,OverclockComponent component,RefreshMovementSpeedModifiersEvent args)
    {
        if (!component.Enabled)
            return;

        args.ModifySpeed(component.OverclockMultiplier);
    }

    private void OnOverclockAction(EntityUid uid, OverclockComponent component, OverclockActionEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;

        ToggleBoost(uid);
    }

    public void ToggleBoost(EntityUid uid)
    {
        if (!TryComp<OverclockComponent>(uid, out var comp))
            return;

        comp.Enabled = !comp.Enabled;

        if (!TryComp<MovementSpeedModifierComponent>(uid, out var movement))
            return;

        
        _movementSpeed.RefreshMovementSpeedModifiers(uid);
        Dirty(uid, comp);
    }


        public override void Update(float frameTime)
    {
        base.Update(frameTime);
        
        var query = EntityQueryEnumerator<OverclockComponent, MechComponent>();

        while (query.MoveNext(out var uid, out var overclock, out var mech))
        {
            if (!overclock.Enabled)
                continue;

            if (mech.Energy <= 0)
            {
                overclock.Enabled = false;
                Dirty(uid, overclock);
                _movementSpeed.RefreshMovementSpeedModifiers(uid);
                continue;
            }

            if (!TryComp<PhysicsComponent>(uid, out var physics))
                continue;

            if (physics.LinearVelocity.Length() < 0.5f)
                continue;

            var drain = (FixedPoint2) (overclock.ExtraPowerConsumption * frameTime);

           
            if (!TryComp<MechComponent>(uid, out var mechid))
                return;

            if (!_mechSystem.TryChangeEnergy(uid, -drain, mech)
           || mech.Energy <= 0)
            {
                overclock.Enabled = false;
                Dirty(uid, overclock);
                _movementSpeed.RefreshMovementSpeedModifiers(uid);
            }

        }
    }
}
