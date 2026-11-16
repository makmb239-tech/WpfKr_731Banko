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

    namespace WpfKr_731Banko
    {
        public partial class MainWindow : Window
        {
            private List<Assortment> assortmentList;
        public MainWindow()
            {
                InitializeComponent();
            }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(PriceTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(QuantityTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(CompanyTextBox.Text))
            {
                string name = NameTextBox.Text;
                string company = CompanyTextBox.Text;

                if (decimal.TryParse(PriceTextBox.Text, out decimal price) &&
                    int.TryParse(QuantityTextBox.Text, out int quantity))
                {
                    Assortment newAssortment = new Assortment(name, company, price, quantity);
                    Repository repository = new Repository();

                    
                    repository.AddAssortment(newAssortment);

                   
                    assortmentList = repository.repo();
                    MedicineListBox.ItemsSource = null;
                    MedicineListBox.ItemsSource = assortmentList;

                    
                    NameTextBox.Clear();
                    PriceTextBox.Clear();
                    QuantityTextBox.Clear();
                    CompanyTextBox.Clear();
                }
                else
                {
                    MessageBox.Show("Некоректні дані для ціни або кількості.");
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, заповніть всі поля.");
            }
        }

            private void Window_Loaded(object sender, RoutedEventArgs e)
            {
                Repository repository = new Repository();
                List<Assortment> assortmentList = repository.repo();
                MedicineListBox.ItemsSource = assortmentList;
            }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if(MedicineListBox.SelectedItem is Assortment selectedAssortment)
            {
                Repository repository = new Repository();
                repository.DeleteAssortment(selectedAssortment.Name);
                assortmentList = repository.repo();
                MedicineListBox.ItemsSource = null;
                MedicineListBox.ItemsSource = assortmentList;
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть препарат для видалення.");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MedicineListBox.SelectedItem is Assortment selectedAssortment)
            {
               
                if (!string.IsNullOrWhiteSpace(NameTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(PriceTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(QuantityTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(CompanyTextBox.Text))
                {
                    string name = NameTextBox.Text;
                    string company = CompanyTextBox.Text;

                    
                    if (decimal.TryParse(PriceTextBox.Text, out decimal price) &&
                        int.TryParse(QuantityTextBox.Text, out int quantity))
                    {
                        
                        Assortment updatedAssortment = new Assortment(name, company, price, quantity);
                        Repository repository = new Repository();

                        
                        repository.UpdateAssortment(selectedAssortment, updatedAssortment);

                       
                        assortmentList = repository.repo();
                        MedicineListBox.ItemsSource = null;
                        MedicineListBox.ItemsSource = assortmentList;

                        
                        NameTextBox.Clear();
                        PriceTextBox.Clear();
                        QuantityTextBox.Clear();
                        CompanyTextBox.Clear();

                        
                    }
                    else
                    {
                        MessageBox.Show("Некоректні дані для ціни або кількості.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Будь ласка, заповніть всі поля для редагування.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть препарат зі списку для редагування.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        
    }
    }
    }