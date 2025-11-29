namespace CustomOperators;

public static class ComposeOperator
{
    // Forward composition operator: f >> g creates a function that applies f then g
    extension<T, TIntermediate, TResult>(Func<T, TIntermediate> func)
    {
        public static Func<T, TResult> operator >>(Func<T, TIntermediate> f, Func<TIntermediate, TResult> g)
            => x => g(f(x));
    }
    
    // Backward composition operator: g << f creates a function that applies f then g
    extension<T, TIntermediate, TResult>(Func<TIntermediate, TResult> func)
    {
        public static Func<T, TResult> operator <<(Func<TIntermediate, TResult> g, Func<T, TIntermediate> f)
            => x => g(f(x));
    }
}
