using System;

public struct StateIdentifier
{
    public Type Type;

    public static StateIdentifier FromState<T>()
    {
        return new StateIdentifier { Type = typeof(T) };
    }
}