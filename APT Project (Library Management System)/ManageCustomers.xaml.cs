using System;
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FinalProject
{
    /// <summary>
    /// Interaction logic for ManageCustomers.xaml
    /// </summary>
    public partial class ManageCustomers : Page
    {
        public ManageCustomers()
        {
            InitializeComponent();
            LoadClients(loadAllDataQuery);
        }
        string loadAllDataQuery = "SELECT ClientID, Name, Contact, Email FROM Clients";
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-TRG5MIA\\MSSQLSERVER01;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False");

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (emailTextBox.Text == "" || contactTextBox.Text == "" || nameTextBox.Text == "")
            {
                MessageBox.Show("Please fill all the fields");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Clients (Name, Contact, Email) VALUES (@Name, @Contact, @Email)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                    cmd.Parameters.AddWithValue("@Contact", contactTextBox.Text);
                    cmd.Parameters.AddWithValue("@Email", emailTextBox.Text);
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        nameTextBox.Text = "";
                        contactTextBox.Text = "";
                        emailTextBox.Text = "";
                        con.Close();
                        LoadClients(loadAllDataQuery);
                    }
                    else
                    {
                        MessageBox.Show("Error adding customer");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        

        private void LoadClients(string query)
        {
            try
            {
                con.Open();
                
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

          
                StackPanel clientsStackPanel = FindName("clientsStackPanel") as StackPanel;
                clientsStackPanel.Children.Clear();

                while (reader.Read())
                {
                    
                    Border border = new Border
                    {
                        BorderThickness = new Thickness(1),
                        BorderBrush = System.Windows.Media.Brushes.Gray,
                        CornerRadius = new CornerRadius(5),
                        Margin = new Thickness(10),
                        Padding = new Thickness(10)
                    };

                    Grid grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                    
                    StackPanel detailsPanel = new StackPanel();
                    detailsPanel.Children.Add(new TextBlock { Text = $"Client Name: {reader["Name"]}", FontWeight = FontWeights.Bold });
                    detailsPanel.Children.Add(new TextBlock { Text = $"Contact: {reader["Contact"]}" });
                    detailsPanel.Children.Add(new TextBlock { Text = $"Email: {reader["Email"]}" });
                    detailsPanel.Children.Add(new TextBlock { Text = $"Client ID: {reader["ClientID"]}" });

                    grid.Children.Add(detailsPanel);

                    
                    StackPanel actionsPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    Button deleteButton = new Button
                    {
                        Content = new Image
                        {
                            Source = new BitmapImage(new Uri("pack://application:,,,/Images/bin.png")),
                            Width = 20,
                            Height = 20
                        },
                        Background = System.Windows.Media.Brushes.Transparent,
                        BorderBrush = System.Windows.Media.Brushes.Transparent,
                        Width = 25,
                        Margin = new Thickness(20, 0, 20, 0),
                        Tag = reader["ClientID"]
                    };
                    deleteButton.Click += DeleteButton_Click;

                    Button updateButton = new Button
                    {
                        Content = new Image
                        {
                            Source = new BitmapImage(new Uri("pack://application:,,,/Images/edit.png")),
                            Width = 20,
                            Height = 20
                        },
                        Background = System.Windows.Media.Brushes.Transparent,
                        BorderBrush = System.Windows.Media.Brushes.Transparent,
                        Width = 25,
                        Tag = reader["ClientID"] 
                    };
                    updateButton.Click += UpdateButton_Click;

                    actionsPanel.Children.Add(updateButton);
                    actionsPanel.Children.Add(deleteButton);
                    

                    grid.Children.Add(actionsPanel);
                    Grid.SetColumn(actionsPanel, 1);

                    border.Child = grid;
                    clientsStackPanel.Children.Add(border);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int clientId = (int)button.Tag;

            try
            {
                con.Open();
                string query = "DELETE FROM Clients WHERE ClientID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", clientId);



                MessageBoxResult promptResult = MessageBox.Show("Are you sure you want to delete this client?", "Delete Client", MessageBoxButton.YesNo);
                if (promptResult == MessageBoxResult.No)
                {
                    return;
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    con.Close();
                    LoadClients(loadAllDataQuery);
                }
                else
                {
                    MessageBox.Show("Error deleting client");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            con.Close();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int clientId = (int)button.Tag;

            try
            {
                con.Open();
                string query = "SELECT Name, Contact, Email FROM Clients WHERE ClientID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", clientId);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    nameTextBox.Text = reader["Name"].ToString();
                    contactTextBox.Text = reader["Contact"].ToString();
                    emailTextBox.Text = reader["Email"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchName = searchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchName) || searchName == "Search for a client")
            {
                MessageBox.Show("Please enter a valid name to search.");
                return;
            }
            string filterQuery = $"SELECT * FROM Clients WHERE Name LIKE '%{searchName}%'";

            LoadClients(filterQuery);
        }
    }
}
