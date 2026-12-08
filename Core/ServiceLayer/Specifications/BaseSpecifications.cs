using System;
using System.Linq.Expressions;
using DomainLayer.Contracts;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public abstract class BaseSpecifications<TEntity, TKey> (Expression<Func<TEntity, bool>>? criteria): ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    // the entity we need
    public Expression<Func<TEntity, bool>>? Criteria { get; } = criteria;

    // which we need with the entity
    public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

    protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
    {
        IncludeExpressions.Add(includeExpression);
    }
}
