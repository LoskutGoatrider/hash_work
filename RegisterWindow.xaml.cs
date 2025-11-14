using hash_work.Model;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Linq;

namespace hash_work
{
        /// <summary>
        /// Логика взаимодействия для RegisterWindow.xaml
        /// </summary>
        public partial class RegisterWindow : Window
        {
                public RegisterWindow()
                {
                        InitializeComponent();
                }

                private void btnRegister_Click(object sender, RoutedEventArgs e)
                {
                        if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                            string.IsNullOrWhiteSpace(txtPassword.Password))
                        {
                                ShowMessage("Заполните все обязательные поля!", false);
                                return;
                        }

                        try
                        {
                                using (var context = new UserAuthEntities())
                                {
                                        // Проверяем, существует ли пользователь
                                        if (context.Users.Any(u => u.Username == txtUsername.Text))
                                        {
                                                ShowMessage("Пользователь с таким именем уже существует!", false);
                                                return;
                                        }

                                        string passwordHash = GetMD5Hash(txtPassword.Password);

                                        // Создаем нового пользователя - ТОЛЬКО то, что требуется в задании
                                        var newUser = new Users
                                        {
                                                Username = txtUsername.Text,
                                                PasswordHash = passwordHash
                                                // UserID - автоинкремент (не указываем)
                                                // Email - не требуется в задании
                                                // RegistrationDate - не требуется в задании
                                        };

                                        // Добавляем пользователя в базу
                                        context.Users.Add(newUser);
                                        context.SaveChanges();

                                        ShowMessage("Регистрация успешна!", true);
                                        ClearForm();
                                }
                        }
                        catch (Exception ex)
                        {
                                ShowMessage("Ошибка: " + ex.Message, false);
                        }
                }

                private void btnBack_Click(object sender, RoutedEventArgs e)
                {
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                }

                private void ShowMessage(string message, bool isSuccess)
                {
                        lblMessage.Text = message;
                        lblMessage.Foreground = isSuccess ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;
                }

                private void ClearForm()
                {
                        txtUsername.Clear();
                        txtPassword.Clear();
                }

                private static string GetMD5Hash(string text)
                {
                        using (var hashAlg = MD5.Create())
                        {
                                byte[] hash = hashAlg.ComputeHash(Encoding.UTF8.GetBytes(text));
                                var builder = new StringBuilder(hash.Length * 2);
                                for (int i = 0; i < hash.Length; i++)
                                {
                                        builder.Append(hash[i].ToString("X2"));
                                }
                                return builder.ToString();
                        }
                }
        }
}
