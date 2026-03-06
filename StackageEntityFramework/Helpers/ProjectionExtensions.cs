using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Query;
using StackageDotNet.BaseClasses;
using System.Collections;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;

namespace StackageDotNet.Helpers;

public static class ProjectionExtensions
{

    public static IQueryable<TEntity> ProjectIds<TEntity>(
        this IQueryable<TEntity> query)
    {
        var entityType = typeof(TEntity);

        var parameter = Expression.Parameter(entityType, "e");

        var bindings = new List<MemberBinding>();

        var entityProperties = entityType.GetProperties();

        foreach (var entityProp in entityProperties)
        {

            Type? innerType = null;
            if (entityProp.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(entityProp.PropertyType)) {
                innerType = entityProp.PropertyType.GenericTypeArguments?.FirstOrDefault();
            }

            if (innerType != null && typeof(ModelBase).IsAssignableFrom(innerType))
            {
                var listProp = entityType.GetProperty($"{entityProp.Name}Ids");

                if (listProp == null)
                    continue;

                var navAccess = Expression.Property(parameter, entityProp);

                var idProp = innerType.GetProperty("Id");

                var navParam = Expression.Parameter(innerType, "n");

                var selectLambda = Expression.Lambda(
                    Expression.Property(navParam, idProp),
                    navParam);

                var selectCall = Expression.Call(
                    typeof(Enumerable),
                    "Select",
                    [innerType, typeof(int)],
                    navAccess,
                    selectLambda);

                var toListCall = Expression.Call(
                    typeof(Enumerable),
                    "ToList",
                    [typeof(int)],
                    selectCall);

                bindings.Add(Expression.Bind(listProp, toListCall));
            }
            var access = Expression.Property(parameter, entityProp);

            bindings.Add(Expression.Bind(entityProp, access));
        }

        var body = Expression.MemberInit(
            Expression.New(entityType),
            bindings);

        var lambda = Expression.Lambda<Func<TEntity, TEntity>>(body, parameter);

        return query.Select(lambda);
    }
}