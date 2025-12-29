using BaltaDapper.Infrastructure;
using Dapper;
using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Repositories;
public class Repository<T> where T : class
{

    public IEnumerable<T> Get()
    {
        using var connection = Database.GetConnection();
        return connection.GetAll<T>();
    }

    public T Get(int id)
    {
        using var connection = Database.GetConnection();
        return connection.Get<T>(id);
    }

    public void Insert(T entity)
    {
        using var connection = Database.GetConnection();
        connection.Insert<T>(entity);
    }

    public void Update(T entity)
    {
        using var connection = Database.GetConnection();
        connection.Update<T>(entity);
    }

    public void Delete(T entity)
    {
        using var connection = Database.GetConnection();
        connection.Delete<T>(entity);
    }

    public void InsertMany(IEnumerable<T> entities)
    {
        using var connection = Database.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            foreach (var entity in entities)
            {
                connection.Insert<T>(entity, transaction);
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
