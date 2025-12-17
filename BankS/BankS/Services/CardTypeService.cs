using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankS.Models;
using Microsoft.Data.SqlClient;

namespace BankS.Services;

public class CardTypeService
{

    public string Create(string name)
    {
        using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
        var query = "INSERT INTO CardTypes VALUES (@name)";
        SqlCommand command = new SqlCommand(query, _connection);
        command.Parameters.AddWithValue("@name", name);
        _connection.Open();
       var rows= command.ExecuteNonQuery();
        if (rows <= 0)
        {
            return "Creating failed!";
        }
        else
        {
            return "CREATED!";
        }
        
    }

    public string Delete(int id) {
        using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
        var query = "Delete CardTypes Where Id=@id";
        SqlCommand sqlCommand = new SqlCommand(query, _connection);
        sqlCommand.Parameters.AddWithValue("@id", id);
        _connection.Open();
        var rows= sqlCommand.ExecuteNonQuery();
        if (rows <= 0)
        {
            return "Delete failed!";
        }
        else
        {
            return "Deleted!";
        }
                

    }
    public string Update(int id,string newName)
    {
        
        using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
        var query = "Update CardTypes Set Name = @newname Where Id=@id";
        SqlCommand sqlCommand = new SqlCommand(query, _connection);
        sqlCommand.Parameters.AddWithValue("@id", id);
        sqlCommand.Parameters.AddWithValue("@newname", newName);
        _connection.Open();
        var rows = sqlCommand.ExecuteNonQuery();
        if (rows <= 0)
        {
            return "Update failed!";
        }
        else
        {
            return "Updated!";
        }


    }

    public List<CardType> GetAll(int page, int size) {
        using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
        var query = "Select * From CardTypes order by Id Offset (@page-1)*@size rows fetch next @size rows only";
        SqlCommand sqlCommand = new SqlCommand(query, _connection);
        sqlCommand.Parameters.AddWithValue("@page", page);
        sqlCommand.Parameters.AddWithValue("@size", size);
        _connection.Open();
        var adapter = new SqlDataAdapter(sqlCommand);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        
        var types = new List<CardType>();
        foreach (DataRow item in dataSet.Tables[0].Rows) {
            var type = new CardType()
            {
                Id = (int)item["ID"],
                Name = item["Name"].ToString()

            };
            types.Add(type);
        }
        return types;
    }

    public CardType GetCardById(int id)
    {
        using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
        var query = "select * from CardTypes where Id=@id";
        SqlCommand sqlCommand = new SqlCommand(query,_connection);
        sqlCommand.Parameters.AddWithValue("@id", id);
        _connection.Open();
        SqlDataReader reader = sqlCommand.ExecuteReader();
        reader.Read();
        var cardType = new CardType()
        {
            Id = (int)reader["ID"],
            Name = reader["Name"].ToString()
        };
        return cardType;



    }




}
