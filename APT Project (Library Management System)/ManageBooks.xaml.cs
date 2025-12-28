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

namespace FinalProject
{
    /// <summary>
    /// Interaction logic for ManageBooks.xaml
    /// </summary>
    public partial class ManageBooks : Page
    {
        public ManageBooks()
        {
            InitializeComponent();
            LoadBooks(loadAllDataQuery);
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-TRG5MIA\\MSSQLSERVER01;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False");

        string loadAllDataQuery = "SELECT Title, Author, ISBN, IsBorrowed, BookID FROM Books";


        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchTitle = searchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchTitle) || searchTitle == "Search for a client")
            {
                MessageBox.Show("Please enter a valid title to search.");
                return;
            }
            string filterQuery = $"SELECT * FROM Books WHERE Title LIKE '%{searchTitle}%'";

            LoadBooks(filterQuery);

        }

        private void addBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (titleTextBox.Text == "" || authorTextBox.Text == "" || isbnTextBox.Text == "")
            {
                MessageBox.Show("Please fill all the fields");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Books (Title, Author, ISBN, IsBorrowed) VALUES (@bookTitle, @authorName, @ISBNNumber, @isBorrowedStatus)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@bookTitle", titleTextBox.Text);
                    cmd.Parameters.AddWithValue("@authorName", authorTextBox.Text);
                    cmd.Parameters.AddWithValue("@ISBNNumber", isbnTextBox.Text);
                    cmd.Parameters.AddWithValue("@IsBorrowedStatus", false);
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        titleTextBox.Text = "";
                        authorTextBox.Text = "";
                        isbnTextBox.Text = "";
                        con.Close();
                        LoadBooks(loadAllDataQuery);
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


        private void LoadBooks(string query)
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();


                booksStackPanel.Children.Clear();

                while (reader.Read())
                {
                    //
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
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) });

                    

                    // Left section: Client details
                    StackPanel detailsPanel = new StackPanel();
                    detailsPanel.Children.Add(new TextBlock { Text = $"BOOK TITLE: {reader["Title"]}", FontWeight = FontWeights.Bold });
                    detailsPanel.Children.Add(new TextBlock { Text = $"Author Name: {reader["Author"]}" });
                    detailsPanel.Children.Add(new TextBlock { Text = $"ISBN: {reader["ISBN"]}" });
                    detailsPanel.Children.Add(new TextBlock { Text = $"Book ID: {reader["BookID"]}" });
                    detailsPanel.Children.Add(new TextBlock
                    {
                        Text = $"AVAILABILITY: {(reader["IsBorrowed"] is bool isBorrowed && !isBorrowed ? "Available" : "Borrowed")}"
                    });

                    grid.Children.Add(detailsPanel);

                    // Right section: Action buttons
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
                        Margin = new Thickness(10, 0, 20, 0),
                        Tag = reader["BookID"]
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
                        Margin = new Thickness(10, 0, 10, 0),
                        Tag = reader["BookID"]
                    };
                    updateButton.Click += UpdateButton_Click;

                    Button borrowButton = new Button
                    {
                        Content = new Image
                        {
                            Source = new BitmapImage(new Uri("pack://application:,,,/Images/borrow.png")),
                            Width = 20,
                            Height = 20
                        },
                        Background = System.Windows.Media.Brushes.Transparent,
                        BorderBrush = System.Windows.Media.Brushes.Transparent,
                        Width = 20,
                        Margin = new Thickness(10, 0, 10, 0),
                        Tag = reader["BookID"]
                    };
                    borrowButton.Click += BorrowButton_Click;

                    actionsPanel.Children.Add(borrowButton);
                    actionsPanel.Children.Add(updateButton);
                    actionsPanel.Children.Add(deleteButton);
                    

                    grid.Children.Add(actionsPanel);
                    Grid.SetColumn(actionsPanel, 1);

                    border.Child = grid;
                    booksStackPanel.Children.Add(border);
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

        private int selectedBookId;
        private void BorrowButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            selectedBookId = (int)button.Tag;

            try
            {
                con.Open();
                string query = "SELECT Title, Author FROM Books WHERE BookID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", selectedBookId);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string title = reader["Title"].ToString();
                    string author = reader["Author"].ToString();

                    borrowBookDetails.Text = $"Book Title: {title}\nAuthor: {author}";
                    borrowForm.Visibility = Visibility.Visible;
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

        private void CancelBorrow_Click(object sender, RoutedEventArgs e)
        {
            borrowForm.Visibility = Visibility.Collapsed;
            clientIdTextBox.Text = "";
            returnDatePicker.SelectedDate = null;
        }

        private void ConfirmBorrow_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(clientIdTextBox.Text) || returnDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int clientId = int.Parse(clientIdTextBox.Text);
            DateTime borrowDate = DateTime.Now;
            DateTime returnDate = (DateTime)returnDatePicker.SelectedDate;

            try
            {
                con.Open();

                
                string insertQuery = "INSERT INTO BorrowRecords (ClientId, BookId, BorrowDate, ReturnDate) VALUES (@ClientId, @BookId, @BorrowDate, @ReturnDate)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                insertCmd.Parameters.AddWithValue("@ClientId", clientId);
                insertCmd.Parameters.AddWithValue("@BookId", selectedBookId);
                insertCmd.Parameters.AddWithValue("@BorrowDate", borrowDate);
                insertCmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                insertCmd.ExecuteNonQuery();

                
                string updateQuery = "UPDATE Books SET IsBorrowed = @IsBorrowed WHERE BookID = @BookId";
                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@IsBorrowed", true);
                updateCmd.Parameters.AddWithValue("@BookId", selectedBookId);
                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Book borrowed successfully!");

                
                borrowForm.Visibility = Visibility.Collapsed;
                clientIdTextBox.Text = "";
                returnDatePicker.SelectedDate = null;
                con.Close();
                LoadBooks(loadAllDataQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int bookId = (int)button.Tag;

            try
            {
                con.Open();
                string query = "DELETE FROM Books WHERE BookID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", bookId);



                MessageBoxResult promptResult = MessageBox.Show("Are you sure you want to delete this Book?", "Delete Book", MessageBoxButton.YesNo);
                if (promptResult == MessageBoxResult.No)
                {
                    return;
                }
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    con.Close();
                    LoadBooks(loadAllDataQuery);
                }
                else
                {
                    MessageBox.Show("Error deleting Book");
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
            int bookId = (int)button.Tag;

            try
            {
                con.Open();
                string query = "SELECT Title, Author, ISBN FROM Books WHERE BookID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", bookId);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    titleTextBox.Text = reader["Title"].ToString();
                    authorTextBox.Text = reader["Author"].ToString();
                    isbnTextBox.Text = reader["ISBN"].ToString();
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

        private void showBorrowedBookButton_Click(object sender, RoutedEventArgs e)
        {
            string borrowedBooksQuery = "SELECT Title, Author, ISBN, IsBorrowed, BookID FROM Books WHERE IsBorrowed = 1";

            try
            {
                LoadBooks(borrowedBooksQuery);
                MessageBox.Show("Showing all borrowed books.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

    }
}
