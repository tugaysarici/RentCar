using Microsoft.EntityFrameworkCore;
using RentCarServer.Domain.Abstractions;
using System.Linq.Expressions;

namespace RentCarServer.Infrastructure;

public static class ExtensionMethods
{
    //When we fetch the records from db, it will shows the record that is not deleted.
    //It will check the IsDeleted column in the related tabl.
    public static void ApplyGlobalFilters(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (typeof(Entity).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                var property = Expression.Property(parameter, nameof(Entity.IsDeleted));
                var condition = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(condition, parameter);

                entityType.SetQueryFilter(lambda);
            }
        }
    }
}