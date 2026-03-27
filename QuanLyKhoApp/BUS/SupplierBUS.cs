using System.Collections.Generic;
using QuanLyKhoApp.DAL;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.BUS
{
    public class SupplierBUS
    {
        private static SupplierBUS instance;
        public static SupplierBUS Instance { get { if (instance == null) instance = new SupplierBUS(); return instance; } }
        private SupplierBUS() { }

        public List<SupplierDTO> GetListSupplier() => SupplierDAL.Instance.GetListSupplier();
        public bool InsertSupplier(string name, string phone, string address) => SupplierDAL.Instance.InsertSupplier(name, phone, address);
        public bool UpdateSupplier(int id, string name, string phone, string address) => SupplierDAL.Instance.UpdateSupplier(id, name, phone, address);
        public bool DeleteSupplier(int id) => SupplierDAL.Instance.DeleteSupplier(id);
    }
}