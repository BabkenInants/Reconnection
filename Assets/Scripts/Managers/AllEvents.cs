using System;
using UnityEngine;

public static class AllEvents
{
    public static event Action DeactivateUnvisibleWallEvent;
    public static event Action<Vector3> OnTeleport;

    public static void RaiseDeactivateUnvisibleWall() => DeactivateUnvisibleWallEvent?.Invoke();

    public static void RaiseOnTeleport(Vector3 position) => OnTeleport?.Invoke(position);
}