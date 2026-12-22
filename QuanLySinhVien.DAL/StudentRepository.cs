using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace QuanLySinhVien.DAL
{
    public class StudentRepository
    {
        public async Task<List<Student>> LayDanhSachAsync()
        {
            using var context = new AppDbContext();
            return await context.Students.ToListAsync();
        }
        public async Task<List<Student>> LaySinhVienDatAsync()
        {
            using var context = new AppDbContext();
            return await context.Students
                .Where(sv => sv.Grade >= 5)
                .OrderByDescending(sv => sv.Grade)
                .ToListAsync();
        }
        public async Task ThemAsync(Student sv)
        {
            using (var context = new AppDbContext())
            {
                context.Students.Add(sv);
                await context.SaveChangesAsync();
            }
        }
        public async Task SuaAsync(Student svMoi)
        {
            using var context = new AppDbContext();
            var sv = await context.Students.FindAsync(svMoi.Id);
            if (sv != null)
            {
                sv.FullName = svMoi.FullName;
                sv.Grade = svMoi.Grade;
                await context.SaveChangesAsync();
            }
        }
        public async Task XoaAsync(int id)
        {
            using var context = new AppDbContext();
            var sv = await context.Students.FindAsync(id);
            if (sv != null)
            {
                context.Students.Remove(sv);
                await context.SaveChangesAsync();
            }
        }
    }
}
