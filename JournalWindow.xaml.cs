using System;
using System.Collections.Generic;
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
    /// <summary>
    /// Логика взаимодействия для JournalWindow.xaml
    /// </summary>
    public partial class JournalWindow : Window
    {
        public JournalWindow()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            string sql = @"
            SELECT
                j.ЗаписьID AS [ID],
                ч.ФИО AS [Читатель],
                б.ФИО AS [Библиотекарь],
                к.НазваниеКниги AS [Книга],
                и.Название AS [Издательство],
                ж.Название AS [Жанр],
                o.ТипОперации AS [Операция],
                j.ДатаОперации AS [Дата выдачи],
                j.СрокВозврата AS [Срок возврата]
            FROM Журнал j
            JOIN Читатели ч ON j.ЧитательID = ч.ЧитательID
            JOIN Библиотекари б ON j.БиблиотекарьID = б.БиблиотекарьID
            JOIN Экземпляры э ON j.ЭкземплярID = э.ЭкземплярID
            JOIN Книги к ON э.КнигаID = к.КнигаID
            JOIN Издательства и ON к.ИздательствоID = и.ИздательствоID
            LEFT JOIN КнигиПоЖанрам кж ON к.КнигаID = кж.КнигаID
            LEFT JOIN Жанры ж ON кж.ЖанрID = ж.ЖанрID
            JOIN Операции o ON j.ОперацияID = o.ОперацияID
            ORDER BY j.ДатаОперации DESC";

            grid.ItemsSource = DatabaseHelper.ExecuteSelect(sql).DefaultView;
        }
    }
}
