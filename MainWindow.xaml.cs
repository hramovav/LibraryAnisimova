using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibraryAnisimova
{
    /// <summary>
    /// Главное окно приложения — меню навигации
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // Обязательно — загружает XAML
        }

        // Обработчик кнопки "Добавить читателя"
        private void AddReader_Click(object sender, RoutedEventArgs e)
        {
            // Создаём экземпляр окна
            var readerWindow = new ReaderWindow();

            // Показываем как модальное окно (нельзя вернуться в главное, пока не закроют)
            readerWindow.ShowDialog();
        }

        // Обработчик кнопки "Добавить книгу"
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var bookWindow = new BookWindow();
            bookWindow.ShowDialog();
        }

        // Обработчик кнопки "Журнал"
        private void ViewJournal_Click(object sender, RoutedEventArgs e)
        {
            var journalWindow = new JournalWindow();
            journalWindow.ShowDialog();
        }

        // Обработчик кнопки "Выход"
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Закрывает главное окно → завершает приложение
        }
    }
}