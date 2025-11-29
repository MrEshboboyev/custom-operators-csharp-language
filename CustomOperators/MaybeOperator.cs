namespace CustomOperators;

public static class MaybeOperator
{
    // Maybe operator: value & fallback (acts like ??)
    extension<T>(T)
    {
        public static T operator &(T value, T fallback)
            => value is not null ? value : fallback;
    }
    
    // Apply operator: func ^ value (equivalent to func(value))
    extension<T, TResult>(Func<T, TResult>)
    {
        public static TResult operator ^(Func<T, TResult> func, T value)
            => func(value);
    }
}
