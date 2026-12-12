using Content.Shared._Triad.Harpy;

namespace Content.Client._Triad.Harpy;

public sealed class HarpyVoiceMimicrySystem : SharedHarpyVoiceMimicrySystem
{
    [SubscribeLocalEvent]
    private void OnHandleState(Entity<HarpyVoiceMimicryComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        UpdateAllowedEmotes(ent);
    }
}
