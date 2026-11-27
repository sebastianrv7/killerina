using UnityEngine;

public static class CheckpointData 
{
    public static bool IsActive { get; private set; }

    public static Vector3 Position { get; private set; }

    public static void Activate(Vector3 position)
    {
        IsActive = true;
        Position = position;
    }

    public static void Reset()
    {
        IsActive = false;
        Position = Vector3.zero;
    }
}
