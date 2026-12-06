using UnityEngine;

namespace RimBridgeServer;

/// <summary>
/// RimWorld 1.6 derives <c>rawType</c> and the modifier flags from <c>type</c> and <c>modifiers</c>,
/// unlike 1.7 where they are separate writable fields.
/// </summary>
internal static class SyntheticEvents
{
    public static void SetType(Event injectedEvent, EventType type)
    {
        injectedEvent.type = type;
    }

    public static void SetModifiers(Event injectedEvent, EventModifiers modifiers)
    {
        injectedEvent.modifiers = modifiers;
    }
}
