using hash_work.Model;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Linq;
using System.Data.Entity;

namespace hash_work
{
        /// <summary>
        /// Логика взаимодействия для MainWindow.xaml
        /// </summary>
        public partial class MainWindow : Window
        {
                public MainWindow()
                {
                        InitializeComponent();
                }

                private void btnLogin_Click(object sender, RoutedEventArgs e)
                {
                        if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                            string.IsNullOrWhiteSpace(txtPassword.Password))
                        {
                                ShowMessage("Заполните все поля!", false);
                                return;
                        }

                        try
                        {
                                using (var context = new UserAuthEntities())
                                {
                                        string inputPasswordHash = GetMD5Hash(txtPassword.Password);

                                        var user = context.Users.FirstOrDefault(u => u.Username == txtUsername.Text);

                                        if (user != null)
                                        {
                                                if (user.PasswordHash == inputPasswordHash)
                                                {
                                                        ShowMessage("Вход выполнен успешно!", true);
                                                        ClearForm();
                                                }
                                                else
                                                {
                                                        ShowMessage("Неверный пароль!", false);
                                                }
                                        }
                                        else
                                        {
                                                ShowMessage("Пользователь не найден!", false);
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                ShowMessage("Ошибка: " + ex.Message, false);
                        }
                }

                private void btnRegister_Click(object sender, RoutedEventArgs e)
                {
                        RegisterWindow registerWindow = new RegisterWindow();
                        registerWindow.Show();
                        this.Hide();
                }

                private void ShowMessage(string message, bool isSuccess)
                {
                        lblMessage.Text = message;
                        lblMessage.Foreground = isSuccess ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;
                }

                private void ClearForm()
                {
                        txtPassword.Password = "";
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

                protected override void OnClosed(EventArgs e)
                {
                        base.OnClosed(e);
                        Application.Current.Shutdown();
                }
        }
}