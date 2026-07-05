using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public class PredicateSpecification<T> : ISpecification<T>
    {
        private readonly Func<T, bool> _predicate;
        public PredicateSpecification(Func<T, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));
            _predicate = predicate;
        }
        public bool IsSatisfiedBy(T candidate)
        {
            return _predicate(candidate);
        }
    }
    public class AndSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _left;
        private readonly ISpecification<T> _right;
        public AndSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            _left = left ?? throw new ArgumentNullException(nameof(left));
            _right = right ?? throw new ArgumentNullException(nameof(right));
        }
        public bool IsSatisfiedBy(T candidate)
        {
            return _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);
        }
    }
    public class OrSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _left;
        private readonly ISpecification<T> _right;
        public OrSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            _left = left ?? throw new ArgumentNullException(nameof(left));
            _right = right ?? throw new ArgumentNullException(nameof(right));
        }
        public bool IsSatisfiedBy(T candidate)
        {
            return _left.IsSatisfiedBy(candidate) || _right.IsSatisfiedBy(candidate);
        }
    }
    public class NotSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _inner;
        public NotSpecification(ISpecification<T> inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }
        public bool IsSatisfiedBy(T candidate)
        {
            return !_inner.IsSatisfiedBy(candidate);
        }
    }
}
