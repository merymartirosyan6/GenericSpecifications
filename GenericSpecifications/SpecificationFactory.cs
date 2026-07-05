using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public static class Specification
    {
        public static ISpecification<T> Create<T>(Func<T, bool> predicate)
        {
            return new PredicateSpecification<T>(predicate);
        }
        public static ISpecification<T> AllOf<T>(params ISpecification<T>[] specs)
        {
            if (specs == null || specs.Length == 0)
                throw new ArgumentException("Specification chain cannot be empty");
            ISpecification<T> result = specs[0];
            for (int i=1; i < specs.Length; i++)
            {
                result = new AndSpecification<T>(result, specs[i]);
            }
            return result;
        }
        public static ISpecification<T> AnyOf<T>(params ISpecification<T>[] specs)
        {
            if (specs == null || specs.Length == 0)
                throw new ArgumentException("Specification chain cannot be empty");
            ISpecification<T> result = specs[0];
            for (int i = 1; i < specs.Length; i++)
            {
                result = new OrSpecification<T>(result, specs[i]);
            }
            return result;
        }
    }
}
