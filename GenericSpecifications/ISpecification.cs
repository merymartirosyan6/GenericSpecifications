using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public interface ISpecification<T>
    {
        bool IsSatisfiedBy(T candidate);
    }
}
