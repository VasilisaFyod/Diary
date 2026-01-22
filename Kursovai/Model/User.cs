using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;
using Kursovai.ViewModel.HintAndPassword;

namespace Kursovai.Model;

public partial class User
{
    public int UserId { get; set; }
    public string? Login { get; set; }
    public string? Password { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastLogin { get; set; }
    public DayOfWeek WeekStartDay { get; set; } = DayOfWeek.Monday;
    public virtual ICollection<Entry> Entries { get; set; } = new List<Entry>();
    [NotMapped]
    private static readonly PasswordHasher _passwordHasher = new PasswordHasher();
    [NotMapped]
    public string? PasswordConf { get; set; }
    public bool IsValid(out string validationMessage)
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(PasswordConf))
        {
            validationMessage = "Заполните все поля.";
            return false;
        }

        else if (!Regex.IsMatch(Login, @"^[a-zA-Z0-9]+$"))
        {
            validationMessage = "Логин должен содержать только латинские буквы и цифры.";
            return false;
        }

        else if (Password.Length < 10 || !IsPasswordValid(Password))
        {
            validationMessage = "Пароль должен содержать как минимум 10 символов, включая буквы, цифры и специальные символы.";
            return false;
        }

        else if (Password != PasswordConf)
        {
            validationMessage = "Пароль и подтверждение пароля должны совпадать.";
            return false;
        }

        validationMessage = string.Empty;
        return true;
    }
    private bool IsPasswordValid(string password)
    {
        return Regex.IsMatch(password, @"[a-zA-Z]") &&
               Regex.IsMatch(password, @"[0-9]") &&
               Regex.IsMatch(password, @"[!@#$%^&*(),.?""{}|<>/]");
    }
    public void HashPassword()
    {
        if (!string.IsNullOrWhiteSpace(Password) && !string.IsNullOrWhiteSpace(PasswordConf))
        {
            Password = _passwordHasher.Hash(Password);
        }
    }
}
