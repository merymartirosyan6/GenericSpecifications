using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public class InRangeSpecification<TEntity, TProperty> : ISpecification<TEntity>
        where TProperty : IComparable<TProperty>
    {
        private readonly Func<TEntity, TProperty> _propertySelector;
        private readonly TProperty _min;
        private readonly TProperty _max;
        public InRangeSpecification(Func<TEntity, TProperty> propertySelector, TProperty min, TProperty max)
        {
            _propertySelector = propertySelector;
            _min = min;
            _max = max;
        }
        public bool IsSatisfiedBy(TEntity candidate)
        {
            TProperty val = _propertySelector(candidate);
            return val.CompareTo(_min) >= 0 && val.CompareTo(_max) <= 0;
        }
    }
    public class PropertyContainsSpecification<TEntity> : ISpecification<TEntity>
    {
        private readonly Func<TEntity, string> _propertySelector;
        private readonly string _searchTerm;
        public PropertyContainsSpecification(Func<TEntity, string> propertySelector, string searchTerm)
        {
            _propertySelector = propertySelector;
            _searchTerm = searchTerm;
        }
        public bool IsSatisfiedBy(TEntity candidate)
        {
            string value = _propertySelector(candidate);
            if (value == null || _searchTerm == null) return false;
            return value.IndexOf(_searchTerm, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
    public class HasAnySpecification<TEntity, TItem> : ISpecification<TEntity>
    {
        private readonly Func<TEntity, IEnumerable<TItem>> _collectionSelector;
        private readonly ISpecification<TItem> _elementSpec;
        public HasAnySpecification(Func<TEntity, IEnumerable<TItem>> collectionSelector, ISpecification<TItem> elementSpec)
        {
            _collectionSelector = collectionSelector;
            _elementSpec = elementSpec;
        }
        public bool IsSatisfiedBy(TEntity candidate)
        {
            var collection = _collectionSelector(candidate);
            if (collection == null) return false;
            foreach (var item in collection)
            {
                if (_elementSpec.IsSatisfiedBy(item)) return true;
            }
            return false;
        }
    }
    public class HasAllSpecification<TEntity, TItem> : ISpecification<TEntity>
    {
        private readonly Func<TEntity, IEnumerable<TItem>> _collectionSelector;
        private readonly ISpecification<TItem> _elementSpec;
        public HasAllSpecification(Func<TEntity, IEnumerable<TItem>> collectionSelector, ISpecification<TItem> elementSpec)
        {
            _collectionSelector = collectionSelector;
            _elementSpec = elementSpec;
        }
        public bool IsSatisfiedBy(TEntity candidate)
        {
            var collection = _collectionSelector(candidate);
            if (collection == null) return false;
            bool hasElements = false;
            foreach (var item in collection)
            {
                hasElements = true;
                if (!_elementSpec.IsSatisfiedBy(item)) return false;
            }
            return hasElements;
        }
    }
}
