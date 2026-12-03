using Content.Shared.Movement.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Mech.Components;
using Robust.Shared.GameObjects;
using Content.Shared.Mech.Events;
using Content.Shared.Movement.Components;
using Content.Shared.Mech.EntitySystems;
using Content.Goobstation.Maths.FixedPoint;

namespace Content.Shared.Mech;

public sealed class OverclockSystem : EntitySystem
{
    [Dependency]
    private readonly SharedMechSystem _mechSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<OverclockComponent, OverclockActionEvent>(OnOverclockAction);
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

        if (comp.Enabled)
        {
            movement.WalkSpeedModifier *= comp.OverclockMultiplier;
            movement.SprintSpeedModifier *= comp.OverclockMultiplier;
        }
        else
        {
            movement.WalkSpeedModifier = 1;
            movement.SprintSpeedModifier = 1;
        }
    }


        public override void Update(float frameTime)
    {
        base.Update(frameTime);
        
        var query = EntityQueryEnumerator<OverclockComponent, MechComponent>();

        while (query.MoveNext(out var uid, out var overlock, out var mech))
        {
            if (!overlock.Enabled)
                continue;

            var drain = overlock.ExtraPowerConsumption * frameTime;

            var energycost = (FixedPoint2) drain;
            if (TryComp<MechComponent>(uid, out var mechid))
                return;

            if (!_mechSystem.TryChangeEnergy(uid, -energycost, mechid))
            {
                if (!TryComp<MovementSpeedModifierComponent>(uid, out var movement))
                    return;
                if (!TryComp<OverclockComponent>(uid, out var comp))
                    return;
                overlock.Enabled = false;
                movement.WalkSpeedModifier = 1;
                movement.SprintSpeedModifier = 1;
                Dirty(uid, comp);
            }

        }
    }
}
