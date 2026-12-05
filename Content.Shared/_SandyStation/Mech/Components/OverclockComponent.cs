using Robust.Shared.GameStates;


namespace Content.Shared.Mech.Components
{

    [RegisterComponent, NetworkedComponent]
    public sealed partial class OverclockComponent : Component
    {
        [DataField]
        public float OverclockMultiplier = 2f;

        [DataField]
        public float ExtraPowerConsumption = 5f;

        [DataField]
        public bool Enabled;
    }
}
