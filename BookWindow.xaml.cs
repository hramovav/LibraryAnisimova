using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LibraryAnisimova
{
    public partial class BookWindow : Window
    {
        public BookWindow()
        {
            InitializeComponent();
            LoadAuthors();
            LoadPublishers();
        }

        private void LoadAuthors()
        {
            DataTable authors = DatabaseHelper.ExecuteSelect("SELECT АвторID, ФИО FROM АвторыКниг");
            cmbAuthor.ItemsSource = authors.DefaultView;
            cmbAuthor.DisplayMemberPath = "ФИО";
            cmbAuthor.SelectedValuePath = "АвторID";
        }

        private void LoadPublishers()
        {
            DataTable pubs = DatabaseHelper.ExecuteSelect("SELECT ИздательствоID, Название FROM Издательства");
            cmbPublisher.ItemsSource = pubs.DefaultView;
            cmbPublisher.DisplayMemberPath = "Название";
            cmbPublisher.SelectedValuePath = "ИздательствоID";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги!");
                return;
            }

            if (cmbAuthor.SelectedValue == null || cmbPublisher.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора и издательство!");
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year))
                year = 0;

            var p = new[]
            {
                new SqlParameter("@title", txtTitle.Text),
                new SqlParameter("@year", year),
                new SqlParameter("@authorId", (int)cmbAuthor.SelectedValue),
                new SqlParameter("@pubId", (int)cmbPublisher.SelectedValue)
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    INSERT INTO Книги (НазваниеКниги, ГодИздания, АвторID, ИздательствоID)
                    VALUES (@title, @year, @authorId, @pubId)", p);

                MessageBox.Show("Книга добавлена!");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
