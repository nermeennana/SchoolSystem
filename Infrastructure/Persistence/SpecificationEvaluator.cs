using System;
using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public static class SpecificationEvaluator
{
    public static IQueryable<TEntity> CreateQuery<TEntity, TKey>
    (IQueryable<TEntity> inputQuery,ISpecifications<TEntity, TKey> specifications)
    where TEntity : BaseEntity<TKey>
    {
        var query = inputQuery;

        if (specifications.Criteria != null)
        {
            query = query.Where(specifications.Criteria);
        }

        foreach(var include in specifications.IncludeExpressions)
        {
            query = query.Include(include);
        }

        return query;
    }
}
