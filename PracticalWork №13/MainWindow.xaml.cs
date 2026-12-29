using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PracticalWork__13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private DispatcherTimer timer;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            timer = new DispatcherTimer();
            timer.Tick += Timer_Tick;
            timer.Interval = new TimeSpan(0, 0, 0, 0, 0);
            timer.IsEnabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime d = DateTime.Now;
            time.Text = d.ToString("HH:mm:ss");
            data.Text = d.ToString("dd.MM.yyyy");
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnInfoProga_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Дана целочисленная матрица \nразмера M * N. Найти номер\nпервого из её столбцов," +
                "содер\nжащих только нечетные числа\nЕсли таких столбцов нет, то\nвывести 0.", "О программе: ", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnInfoCreator_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Лосева Анастасия Игоревна \nСтудентка группы ИСП-31", "О создателе", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        /// <summary>
        /// Создание класса для передачи данных количества строк и столбцов, иными слова размера таблицы
        /// </summary>
        public static class data1
        {
            public static int ColumnCount;
            public static int RowCount;
            public static bool SaveSettinhsTable;
        }

        /// <summary>
        /// Метод для открытия окна для указания размера таблицы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openSettingsWindow_Click(object sender, RoutedEventArgs e)
        {
            Settings settings = new Settings();
            settings.Owner = this;
            settings.Show();

            tbNumCol.Text = data1.ColumnCount.ToString();
            tbNumRow.Text = data1.RowCount.ToString();
            data1.SaveSettinhsTable = false;

            this.IsEnabled = false;
            settings.Closed += (s, args) => this.IsEnabled = true;
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            if (data1.SaveSettinhsTable == true)
            {
                tbNumCol.Text = data1.ColumnCount.ToString();
                tbNumRow.Text = data1.RowCount.ToString();

                StreamWriter writer = new StreamWriter("config.ini");
                writer.WriteLine(data1.ColumnCount);
                writer.WriteLine(data1.RowCount);
                writer.Close();

                data1.SaveSettinhsTable = true;
            }
        }

        int indexColumn;
        int indexRow;
        int[,] matr;
        int randMax;
        bool openfile;

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Visibility == Visibility.Hidden)
            {
                dataGrid.Visibility = Visibility.Visible;
                hideTable.IsEnabled = true;
                showTable.IsEnabled = false;
            }

            tbRez.Clear();

            LibMatr create = new LibMatr();
            matr = create.CreateTable(dataGrid, indexColumn, indexRow);
            dataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;

            razmerTable.Text = $"{matr.GetLength(0)}*{matr.GetLength(1)}";
            razmerTable.Visibility = Visibility.Visible;
        }

        private void btnCreatePolzovatel_Click(object sender, RoutedEventArgs e)
        {
            if (Int32.TryParse(tbNumCol.Text, out indexColumn) && Int32.TryParse(tbNumRow.Text, out indexRow))
            {
                tbRez.Clear();

                indexColumn = Convert.ToInt32(tbNumCol.Text);
                indexRow = Convert.ToInt32(tbNumRow.Text);

                if (dataGrid.Visibility == Visibility.Hidden)
                {
                    dataGrid.Visibility = Visibility.Visible;
                    hideTable.IsEnabled = true;
                    showTable.IsEnabled = false;
                }

                LibMatr createPolz = new LibMatr();
                matr = createPolz.CreatePolzovatel(dataGrid, indexColumn, indexRow);
                dataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;

                razmerTable.Text = $"{matr.GetLength(0)}*{matr.GetLength(1)}";
                razmerTable.Visibility = Visibility.Visible;
            }
            else MessageBox.Show("Введены некоррентные значения!", "Ошибка:", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            if (matr != null && Int32.TryParse(tbDiapozon.Text, out randMax))
            {
                tbRez.Clear();

                randMax = Convert.ToInt32(tbDiapozon.Text);

                if (dataGrid.Visibility == Visibility.Hidden)
                {
                    dataGrid.Visibility = Visibility.Visible;
                    hideTable.IsEnabled = true;
                    showTable.IsEnabled = false;
                }

                LibMatr fill = new LibMatr();
                matr = fill.FillTable(dataGrid, indexColumn, indexRow, randMax);
                dataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;

                razmerTable.Text = $"{matr.GetLength(0)}*{matr.GetLength(1)}";
                razmerTable.Visibility = Visibility.Visible;
            }
            else MessageBox.Show("   Вы не создали таблицу,или \nввели некорректные значения!", "Ошибка:", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void dataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexRow = e.Row.GetIndex();
            int indexColumn = e.Column.DisplayIndex;
            if (Int32.TryParse(((TextBox)e.EditingElement).Text, out int newValue))
                matr[indexRow, indexColumn] = newValue; tbRez.Clear();
        }

        private void dataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var grid = sender as DataGrid;
            if (grid != null)
            {
                DataGridRow row = (DataGridRow)grid.ItemContainerGenerator.ContainerFromItem(grid.SelectedItem);
                if (row != null && grid.CurrentColumn != null)
                {
                    int indexRow = grid.ItemContainerGenerator.IndexFromContainer(row);
                    int indexColumn = grid.CurrentColumn.DisplayIndex;

                    numberCell.Visibility = Visibility.Visible;
                    numberCell.Text = $"{indexRow + 1}*{indexColumn + 1}";
                }
            }
        }

        private void btnCalc_Click(object sender, RoutedEventArgs e)
        {
            tbRez.Clear();

            if (dataGrid.ItemsSource != null)
            {
                int col = VisualArray.CalcFunction(matr);
                if (col == -1)
                {
                    tbRez.Text = $"0";
                }
                else tbRez.Text = $"{col + 1}";
            }
            else MessageBox.Show("Таблицы не существует.\nСоздайте её!", "Ошибка:", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Visibility == Visibility.Visible)
            {
                dataGrid.Visibility = Visibility.Hidden;
                hideTable.IsEnabled = false;
                showTable.IsEnabled = true;
            }

            LibMatr clear = new LibMatr();
            clear.AllClear(dataGrid, out matr, tbNumCol, tbNumRow, tbDiapozon, tbRez);

            razmerTable.Visibility = Visibility.Hidden;
            numberCell.Visibility = Visibility.Hidden;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (matr != null)
            {
                LibMatr SaveFileManager = new LibMatr();
                SaveFileManager.SaveDataToFile(matr);
            }
            else MessageBox.Show("Нет данных для сохранения.\nВведите значения!", "Ошибка:", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            LibMatr OpenFileMenedger = new LibMatr();
            OpenFileMenedger.OpenDataToFile(out matr, out openfile);

            if (openfile == true)
            {
                if (dataGrid.Visibility == Visibility.Hidden)
                {
                    dataGrid.Visibility = Visibility.Visible;
                    hideTable.IsEnabled = true;
                    showTable.IsEnabled = false;
                }

                dataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            }
            else matr = null;
        }

        private void btnShowTable_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Visibility == Visibility.Hidden)
            {
                dataGrid.Visibility = Visibility.Visible;
                hideTable.IsEnabled = true;
                showTable.IsEnabled = false;
            }
        }

        private void btnHideTable_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Visibility == Visibility.Visible)
            {
                dataGrid.Visibility = Visibility.Hidden;
                hideTable.IsEnabled = false;
                showTable.IsEnabled = true;
            }
        }
    }
}