using Robust.Shared.GameStates;


namespace Content.Shared.Mech.Components
{

    [RegisterComponent, NetworkedComponent]
    public sealed partial class MechWallBumpComponent : Component
    {
        [DataField]
        public float BumpDamage = 50f;

        [DataField]
        public float MaxBumpDamage = 800f;

        [DataField]
        public float MinimumBumpSpeed = 0.2f;

        [DataField]
        public bool BumpingEnabled = true;

        [DataField]
        public bool ActivateOnOverclock = false;

        [DataField]
        public TimeSpan BumpCooldown = TimeSpan.FromSeconds(.3);

        [ViewVariables]
        public TimeSpan NextBumpTime = TimeSpan.Zero;
    }
}
