using System;
using System.Linq.Expressions;
using DomainLayer.Models;

namespace DomainLayer.Contracts;

public interface ISpecifications <TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    Expression<Func<TEntity, bool>>? Criteria { get; }
    List<Expression<Func<TEntity, object>>> IncludeExpressions { get; }

}
