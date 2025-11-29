namespace CustomOperators;

public static class SafeNavigationOperator
{
    // Safe navigation operator for objects: obj % accessor
    extension<T, TResult>(T) where T : class
    {
        public static TResult? operator %(T obj, Func<T, TResult?> accessor)
            => obj is not null ? accessor(obj) : default;
    }
    
    // Safe navigation operator for collections: collection % index
    extension<T>(IList<T>) where T : class
    {
        public static T? operator %(IList<T> collection, int index)
            => collection is not null && index >= 0 && index < collection.Count ? collection[index] : default;
    }
}
