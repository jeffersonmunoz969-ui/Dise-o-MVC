using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using PRACTICA_MVC.Models;

namespace PRACTICA_MVC.Models
{

    public class CapaDatos
    {
        // Obtener cadena de conexión desde Web.config
        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["CnnStr"].ConnectionString;
        }

        
        // MÉTODOS DEL EMPLEADO
        
        public List<Empleado> ListarEmpleados()
        {
            var lista = new List<Empleado>();
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_EMPLEADOS", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Empleado
                    {
                        IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Cargo = dr["Cargo"].ToString(),
                        Salario = Convert.ToDecimal(dr["Salario"]),
                        FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                        Email = dr["Email"].ToString(),
                        Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    });
                }
            }
            return lista;
        }

        public Empleado ObtenerEmpleado(int id)
        {
            Empleado emp = null;
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_OBTENER_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    emp = new Empleado
                    {
                        IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Cargo = dr["Cargo"].ToString(),
                        Salario = Convert.ToDecimal(dr["Salario"]),
                        FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                        Email = dr["Email"].ToString(),
                        Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    };
                }
            }
            return emp;
        }

        public bool InsertarEmpleado(Empleado e)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@Cargo", e.Cargo);
                cmd.Parameters.AddWithValue("@Salario", e.Salario);
                cmd.Parameters.AddWithValue("@FechaIngreso", e.FechaIngreso);
                cmd.Parameters.AddWithValue("@Email", e.Email);
                cmd.Parameters.AddWithValue("@Telefono", (object)e.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarEmpleado(Empleado e)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", e.IdEmpleado);
                cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@Cargo", e.Cargo);
                cmd.Parameters.AddWithValue("@Salario", e.Salario);
                cmd.Parameters.AddWithValue("@FechaIngreso", e.FechaIngreso);
                cmd.Parameters.AddWithValue("@Email", e.Email);
                cmd.Parameters.AddWithValue("@Telefono", (object)e.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarEmpleado(int id)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", id);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        
        // MÉTODOS DEL CLIENTE
        

        public List<Cliente> ListarClientes()
        {
            var lista = new List<Cliente>();
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_CLIENTES", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = Convert.ToInt32(dr["IdCliente"]),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Documento = dr["Documento"].ToString(),
                        Email = dr["Email"].ToString(),
                        Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                        Direccion = dr["Direccion"] == DBNull.Value ? "" : dr["Direccion"].ToString(),
                        Ciudad = dr["Ciudad"] == DBNull.Value ? "" : dr["Ciudad"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    });
                }
            }
            return lista;
        }

        public Cliente ObtenerCliente(int id)
        {
            Cliente cli = null;
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_OBTENER_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cli = new Cliente
                    {
                        IdCliente = Convert.ToInt32(dr["IdCliente"]),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Documento = dr["Documento"].ToString(),
                        Email = dr["Email"].ToString(),
                        Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                        Direccion = dr["Direccion"] == DBNull.Value ? "" : dr["Direccion"].ToString(),
                        Ciudad = dr["Ciudad"] == DBNull.Value ? "" : dr["Ciudad"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    };
                }
            }
            return cli;
        }

        public bool InsertarCliente(Cliente c)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                cmd.Parameters.AddWithValue("@Documento", c.Documento);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Ciudad", (object)c.Ciudad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarCliente(Cliente c)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                cmd.Parameters.AddWithValue("@Documento", c.Documento);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Ciudad", (object)c.Ciudad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarCliente(int id)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", id);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        
        // MÉTODOS DEL PRODUCTO
        

        public List<Producto> ListarProductos()
        {
            var lista = new List<Producto>();
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_PRODUCTOS", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(dr["IdProducto"]),
                        Codigo = dr["Codigo"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"] == DBNull.Value ? "" : dr["Descripcion"].ToString(),
                        Precio = Convert.ToDecimal(dr["Precio"]),
                        Stock = Convert.ToInt32(dr["Stock"]),
                        Categoria = dr["Categoria"] == DBNull.Value ? "" : dr["Categoria"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    });
                }
            }
            return lista;
        }

        public Producto ObtenerProducto(int id)
        {
            Producto prod = null;
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_OBTENER_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    prod = new Producto
                    {
                        IdProducto = Convert.ToInt32(dr["IdProducto"]),
                        Codigo = dr["Codigo"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"] == DBNull.Value ? "" : dr["Descripcion"].ToString(),
                        Precio = Convert.ToDecimal(dr["Precio"]),
                        Stock = Convert.ToInt32(dr["Stock"]),
                        Categoria = dr["Categoria"] == DBNull.Value ? "" : dr["Categoria"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"])
                    };
                }
            }
            return prod;
        }

        public bool InsertarProducto(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object)p.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)p.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarProducto(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object)p.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)p.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarProducto(int id)
        {
            using (SqlConnection cn = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", id);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
