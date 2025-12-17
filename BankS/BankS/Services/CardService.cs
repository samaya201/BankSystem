using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankS.Models;
using Microsoft.Data.SqlClient;

namespace BankS.Services
{
    public class CardService
    {
        public string Create(string cardCode,int cvv,int month,int year,int cardTypeId)
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var query = "INSERT INTO Cards VALUES ('@cardCode',@cvv,@month,@year,@cardTypeId)";
            SqlCommand command = new SqlCommand(query, _connection);
            command.Parameters.AddWithValue("@cardCode", cardCode);
            command.Parameters.AddWithValue("@cvv", cvv);
            command.Parameters.AddWithValue("@month", month);
            command.Parameters.AddWithValue("@year", year);
            command.Parameters.AddWithValue("@cardTypeId", cardTypeId);
            _connection.Open();
            var rows = command.ExecuteNonQuery();
            if (rows <= 0)
            {
                return "Creating failed!";
            }
            else
            {
                return "CREATED!";
            }

        }
        public string Delete(int id)
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var query = "Delete Cards Where Id=@id";
            SqlCommand sqlCommand = new SqlCommand(query, _connection);
            sqlCommand.Parameters.AddWithValue("@id", id);
            _connection.Open();
            var rows = sqlCommand.ExecuteNonQuery();
            if (rows <= 0)
            {
                return "Delete failed!";
            }
            else
            {
                return "Deleted!";
            }


        }
        public string Update(int id, string cardCode , int cvv,int month,int year)
        {

            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var query = "Update Cards Set Name = @newname Where Id=@id";
            SqlCommand sqlCommand = new SqlCommand(query, _connection);
            sqlCommand.Parameters.AddWithValue("@id", id);
            sqlCommand.Parameters.AddWithValue("@cardCode", cardCode);
            sqlCommand.Parameters.AddWithValue("@cvv", cvv);
            sqlCommand.Parameters.AddWithValue("@month", month);
            sqlCommand.Parameters.AddWithValue("@year", year);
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
        public List<Card> GetAll(int page, int size)
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var query = "Select * From Cards order by Id Offset (@page-1)*@size rows fetch next @size rows only";
            SqlCommand sqlCommand = new SqlCommand(query, _connection);
            sqlCommand.Parameters.AddWithValue("@page", page);
            sqlCommand.Parameters.AddWithValue("@size", size);
            _connection.Open();
            var adapter = new SqlDataAdapter(sqlCommand);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet);

            var types = new List<Card>();
            foreach (DataRow item in dataSet.Tables[0].Rows)
            {
                var type = new Card()
                {
                    Id = (int)item["ID"],
                    CardCode = item["CardCode"].ToString(),
                    CvCode =(int) item["CvCode"],
                    Month = (int)item["Month"],
                    Year = (int)item["Year"]



                };
                types.Add(type);
            }
            return types;
        }

    }
}
