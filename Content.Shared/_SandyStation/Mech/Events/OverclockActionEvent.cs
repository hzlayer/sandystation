using Robust.Shared.Serialization;
using Content.Shared.Actions;

namespace Content.Shared.Mech.Events;

[Serializable, NetSerializable]
public sealed partial class OverclockActionEvent : InstantActionEvent;
