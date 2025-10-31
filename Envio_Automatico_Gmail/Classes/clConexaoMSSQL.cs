using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class clConexaoMSSQL
{
    private string servidor = "";
    private string usuario = "";
    private string senha = "";
    private string banco = "";
    private string _erro = "";
    private bool conectado = false;
    private SqlConnection sqlConn = new SqlConnection();

    public clConexaoMSSQL(string server, string user, string passwd, string database)
    {
        servidor = server;
        usuario = user;
        senha = passwd;
        banco = database;
    }

    public string Erro => _erro;

    public bool Conectar()
    {
        try
        {
            sqlConn.ConnectionString = $"Data Source={servidor};Initial Catalog={banco};User ID={usuario};Password={senha}";
            sqlConn.Open();
            conectado = true;
            return true;
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
            conectado = false;
            return false;
        }
    }

    public bool Desconectar()
    {
        try
        {
            sqlConn.Close();
            conectado = false;
            return true;
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
            return false;
        }
    }

    public DataTable Consulta(string sql)
    {
        try
        {
            DataTable dt = new DataTable();
            if (!conectado) Conectar();

            using (SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn))
            {
                da.Fill(dt);
            }

            Desconectar();
            return dt;
        }
        catch (Exception ex)
        {
            _erro = $"Falha ao executar consulta => {ex.Message}";
            return new DataTable();
        }
    }

    public bool ExecutaComando(string sql)
    {
        try
        {
            if (!conectado) Conectar();

            using (SqlCommand cmd = new SqlCommand(sql, sqlConn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
            }

            Desconectar();
            return true;
        }
        catch (Exception ex)
        {
            _erro = $"Falha ao executar comando => {ex.Message}";
            return false;
        }
    }

    public DataTable ConsultaParametrizada(string sql, Dictionary<string, object> parametros)
    {
        try
        {
            DataTable dt = new DataTable();
            if (!conectado) Conectar();

            using (SqlCommand cmd = new SqlCommand(sql, sqlConn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;

                if (parametros != null)
                {
                    foreach (var par in parametros)
                    {
                        cmd.Parameters.AddWithValue(par.Key, par.Value);
                    }
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            Desconectar();
            return dt;
        }
        catch (Exception ex)
        {
            _erro = $"Falha ao executar consulta => {ex.Message}";
            return new DataTable();
        }
    }

    internal DataTable ConsultaParametrizada(object queryGetUser, Dictionary<string, object> parametros)
    {
        throw new NotImplementedException();
    }
}
