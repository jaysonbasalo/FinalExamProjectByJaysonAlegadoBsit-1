using System.Windows;
using System.Windows.Controls;

namespace FinalExamProjectByJaysonAlegadoBsit_1
{
    public partial class MainWindow : Window
    {
       
        private string[] fullnames = new string[2];
        private string[] ages = new string[2];
        private string[] puroks = new string[2];
        private string[] genders = new string[2];

        private int count = 0;

        public MainWindow()
        {
            InitializeComponent();
            RefreshDataGrid();
        }

        // SAVE BUTTON
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string fullname = txtFullname.Text.Trim();
            string age = txtAge.Text.Trim();

            string purok = "";
            if (comboBoxPurok.SelectedItem is ComboBoxItem item)
                purok = item.Content.ToString();

            string gender = GetGender();

            // Validation
            if (string.IsNullOrEmpty(fullname) ||
                string.IsNullOrEmpty(age) ||
                string.IsNullOrEmpty(purok) ||
                string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // Resize if needed
            if (count == fullnames.Length)
                ResizeArrays();

            // Store data
            fullnames[count] = fullname;
            ages[count] = age;
            puroks[count] = purok;
            genders[count] = gender;

            count++;

            ClearForm();
            RefreshDataGrid();
        }

        // RESIZE ARRAYS
        private void ResizeArrays()
        {
            int newSize = fullnames.Length * 2;

            string[] newFullnames = new string[newSize];
            string[] newAges = new string[newSize];
            string[] newPuroks = new string[newSize];
            string[] newGenders = new string[newSize];

            for (int i = 0; i < count; i++)
            {
                newFullnames[i] = fullnames[i];
                newAges[i] = ages[i];
                newPuroks[i] = puroks[i];
                newGenders[i] = genders[i];
            }

            fullnames = newFullnames;
            ages = newAges;
            puroks = newPuroks;
            genders = newGenders;
        }

        // GET GENDER
        private string GetGender()
        {
            if (rbOne.IsChecked == true) return "Male";
            if (rbTwo.IsChecked == true) return "Female";
            return "";
        }

        // CLEAR FORM
        private void ClearForm()
        {
            txtFullname.Clear();
            txtAge.Clear();
            comboBoxPurok.SelectedIndex = -1;

            rbOne.IsChecked = false;
            rbTwo.IsChecked = false;
        }

        // DATAGRID SELECTION
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDeleteData.IsEnabled = dataGrid.SelectedItem != null;
        }

        // DELETE BUTTON
        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Person selected)
            {
                int index = -1;

                for (int i = 0; i < count; i++)
                {
                    if (fullnames[i] == selected.Fullname &&
                        ages[i] == selected.Age &&
                        puroks[i] == selected.Purok &&
                        genders[i] == selected.Gender)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    // Shift left
                    for (int i = index; i < count - 1; i++)
                    {
                        fullnames[i] = fullnames[i + 1];
                        ages[i] = ages[i + 1];
                        puroks[i] = puroks[i + 1];
                        genders[i] = genders[i + 1];
                    }

                    count--;
                    RefreshDataGrid();
                }
            }
        }

        // REFRESH DATAGRID
        private void RefreshDataGrid()
        {
            Person[] displayArray = new Person[count];

            for (int i = 0; i < count; i++)
            {
                displayArray[i] = new Person
                {
                    Fullname = fullnames[i],
                    Age = ages[i],
                    Purok = puroks[i],
                    Gender = genders[i]
                };
            }

            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = displayArray;
        }
    }

    // MODEL CLASS
    public class Person
    {
        public required string Fullname { get; set; }
        public required string Age { get; set; }
        public required string Purok { get; set; }
        public required string Gender { get; set; }
    }
}