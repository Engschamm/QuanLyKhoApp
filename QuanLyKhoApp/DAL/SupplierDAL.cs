using System;
using System.Collections.Generic;
using System.Data;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.DAL
{
    public class SupplierDAL
    {
        private static SupplierDAL instance;
        public static SupplierDAL Instance { get { if (instance == null) instance = new SupplierDAL(); return instance; } }
        private SupplierDAL() { }

        public List<SupplierDTO> GetListSupplier()
        {
            List<SupplierDTO> list = new List<SupplierDTO>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM Supplier");
            foreach (DataRow item in data.Rows) list.Add(new SupplierDTO(item));
            return list;
        }

        public bool InsertSupplier(string name, string phone, string address)
        {
            string query = "INSERT INTO Supplier (Name, Phone, Address) VALUES ( @name , @phone , @address )";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, phone, address }) > 0;
        }

        public bool UpdateSupplier(int id, string name, string phone, string address)
        {
            string query = "UPDATE Supplier SET Name = @name , Phone = @phone , Address = @address WHERE Id = @id";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, phone, address, id }) > 0;
        }

        public bool DeleteSupplier(int id)
        {
            string query = "DELETE FROM Supplier WHERE Id = @id";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}