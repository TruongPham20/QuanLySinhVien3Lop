using System;
using System.Collections.Generic;
using System.Text;
using QuanLySinhVien.DAL;
namespace QuanLySinhVien.BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repository;
        public StudentService() : this(new StudentRepository()) { }
        public StudentService(StudentRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Student>> LayDanhSachAsync()
        {
            return await _repository.LayDanhSachAsync();
        }
        public async Task<List<Student>> LocSinhVienDatAsync()
        {
            return await _repository.LaySinhVienDatAsync();
        }
        public async Task ThemSinhVienAsync(string hoTen, double diem)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new ArgumentException("Họ tên không được để trống!");

            if (diem < 0 || diem > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10!");

            Student svMoi = new Student { FullName = hoTen.Trim(), Grade = diem };
            await _repository.ThemAsync(svMoi);
        }

        public async Task SuaSinhVienAsync(int id, string hoTen, double diem)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new ArgumentException("Họ tên không được để trống!");

            if (diem < 0 || diem > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10!");

            Student svMoi = new Student { Id = id, FullName = hoTen.Trim(), Grade = diem };
            await _repository.SuaAsync(svMoi);
        }

        public async Task XoaSinhVienAsync(int id)
        {
            await _repository.XoaAsync(id);
        }
    }
}
