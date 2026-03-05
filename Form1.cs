using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PasswordChecker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheckPassword_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль для проверки!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool lengthValid = CheckPasswordLength(password);
            bool digitsValid = CheckPasswordDigits(password);

            ShowPasswordStrength(lengthValid, digitsValid);
            UpdateUI(lengthValid, digitsValid);
        }

        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPasswordDigits(string password)
        {
            // Проверяем наличие хотя бы одной цифры
            return Regex.IsMatch(password, @"\d");
        }

        private void ShowPasswordStrength(bool lengthValid, bool digitsValid)
        {
            string strength;
            Color strengthColor;

            if (lengthValid && digitsValid)
            {
                strength = "Надёжный";
                strengthColor = Color.Green;
            }
            else if (lengthValid || digitsValid)
            {
                strength = "Средний";
                strengthColor = Color.Orange;
            }
            else
            {
                strength = "Слабый";
                strengthColor = Color.Red;
            }

            lblStrength.Text = $"Надёжность пароля: {strength}";
            lblStrength.ForeColor = strengthColor;
        }

        private void UpdateUI(bool lengthValid, bool digitsValid)
        {
            // Обновляем индикаторы проверки
            lblLengthCheck.Text = lengthValid ? "✓ Длина: OK (≥ 8 символов)" : "✗ Длина: минимум 8 символов";
            lblLengthCheck.ForeColor = lengthValid ? Color.Green : Color.Red;

            lblDigitsCheck.Text = digitsValid ? "✓ Цифры: OK (есть цифра)" : "✗ Цифры: нужна хотя бы 1 цифра";
            lblDigitsCheck.ForeColor = digitsValid ? Color.Green : Color.Red;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            // Очищаем результаты при изменении текста
            lblStrength.Text = "Надёжность пароля: не проверено";
            lblStrength.ForeColor = Color.Black;
            lblLengthCheck.Text = "Длина: ожидание проверки...";
            lblLengthCheck.ForeColor = Color.Gray;
            lblDigitsCheck.Text = "Цифры: ожидание проверки...";
            lblDigitsCheck.ForeColor = Color.Gray;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Показываем/скрываем пароль
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
