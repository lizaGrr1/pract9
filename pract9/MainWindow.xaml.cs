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

namespace pract9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            numbers = new List<Int32>(); //Создание пустой коллекции для хранения чисел
            UpdateInterface(); //Вызов метода для очистки интерфейса
        }
        private IList<Int32> numbers; // Коллекция для хранения введенных пользователем чисел
        private int collectionType = 0; // Переменная для хранения типа коллекции

        //Кнопка добавить
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (int.TryParse(tbNumber.Text, out int number)) //Преобразование текста в число
                {
                    // Добавляем число в коллекцию
                    numbers.Add(number);

                    UpdateInterface(); // Перерисовываем список чисел на экране
                    tbNumber.Clear(); // Очищаем текстовое поле для нового числа
                    tbNumber.Focus(); // Устанавливаем курсор на это текстовое поле
                }
                else //Если пользователь ввел не число
                {
                    MessageBox.Show("Пожалуйста, введите корректное число!");
                }
            }
            catch (Exception ex) // Обработка иной ошибки
            {
                MessageBox.Show("Ошибка при добавлении числа: {ex.Message}");
            }
        }

        //Кнопка расчета
        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (numbers.Count == 0) // Проверка числа на его наличие в коллекции 
            {
                // Если коллекция пуста, показываем сообщение и выходим из метода
                MessageBox.Show("Сначала добавьте числа в коллекцию!");
                return;
            }

            try
            {
                // Используем LINQ для вычисления среднего отрицательных чисел
                var negativeNumbers = numbers.Where(n => n < 0);

                if (negativeNumbers.Any())
                {
                    double average = negativeNumbers.Average();
                    MessageBox.Show($"Среднее отрицательных чисел: {average:F2}");
                }
                else
                {
                    MessageBox.Show("Отрицательных чисел нет в коллекции");
                }
            }
            catch (Exception ex) // Обработка ошибок при вычислении
            {
                MessageBox.Show($"Ошибка при вычислении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Кнопка для очистки
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            numbers.Clear();
            UpdateInterface(); 
            tbNumber.Focus();
        }

        // Меню. Действия
        private void miActions_Click(object sender, RoutedEventArgs e)
        {

        }
        // Информация о программе
        private void miInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("\r\nПрактическая работа №9. \r\nСоставьте программу вычисления среднего арифметического отрицательных элементов. \r\nРаботу выполнила Герасева Елизавета Викторовна.");
        }
        // Выход из программы
        private void miExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //Метод для очистки интерфейса
        private void UpdateInterface()
        {
            // Очистить список
            lstNumbers.Items.Clear();

            // Добавить все числа по порядку
            for (int i = 0; i < numbers.Count; i++)
            {
                lstNumbers.Items.Add(numbers[i].ToString());
            }
        }
    }
}