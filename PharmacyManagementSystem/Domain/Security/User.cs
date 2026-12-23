using System.Diagnostics.CodeAnalysis;﻿
using System.Security.Cryptography;
using System.Text;

namespace PharmacyManagementSystem.Domain.Security
{
    public class User
    {
        public string Name { get; }
        private string _passwordHash;
        public decimal Salary { get; private set; }
        public Role UserRole {  get; private set; }

        public User(string name, string password, decimal salary, Role userRole)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("User name can not be null or white space", nameof(name));
            }

            Name = name.Trim();
            UpdateUserPassword(password);
            UpdateUserSalary(salary);
            UpdateUserRole(userRole);
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }

        public bool CheckPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            return _passwordHash == HashPassword(password);
        }
        public bool CanDo(Permissions permission)
        {
            return UserRole.HasPermission(permission);
        }
        public void UpdateUserRole(Role newRole)
        {
            if (newRole is null)
            {
                throw new ArgumentNullException(nameof(newRole), "User role can not be null");
            } 
            UserRole = newRole;
        }
        public void UpdateUserSalary(decimal newSalary)
        {
            if (newSalary <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newSalary), "User salary must be greater than zero");
            }
            Salary = newSalary;
        }
        public void UpdateUserPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ArgumentException("User password can not be null or less than 6 characters", nameof(password));
            }
            _passwordHash = HashPassword(password);
        }

    }
}
