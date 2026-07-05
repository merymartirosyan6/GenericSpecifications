using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public static class SpecificationExtensions
    {
        public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
        {
            return new AndSpecification<T>(left, right);
        }
        public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
        {
            return new OrSpecification<T>(left, right);
        }
        public static ISpecification<T> Not<T> (this ISpecification<T> spec)
        {
            return new NotSpecification<T>(spec);
        }

        public static IEnumerable<T> Where<T> (this IEnumerable<T> source, ISpecification<T> spec)
        {
            foreach (var item in source)
            {
                if(spec.IsSatisfiedBy(item))
                {
                    yield return item;
                }
            }
        }
        public static bool Any<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            foreach (var item in source)
            {
                if(spec.IsSatisfiedBy(item))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool All<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            foreach (var item in source)
            {
                if (!spec.IsSatisfiedBy(item))
                {
                    return false;
                }
            }
            return true;
        }
        public static T FirstOrDefault<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    return item;
                }
            }
            return default;
        }
        public static int Count<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            int count = 0;
            foreach(var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    count++;
                }
            }
            return count;
        }
    }
}
