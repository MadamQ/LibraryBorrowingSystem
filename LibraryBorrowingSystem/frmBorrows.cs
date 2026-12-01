using Microsoft.Data.SqlClient;
using System.Data;
namespace LibraryBorrowingSystem
{
    public partial class frmBorrows : Form
    {
        public frmBorrows()
        {
            InitializeComponent();
        }

        private const string ConnectionString =
             "Server=localhost;Database=library;Trusted_Connection=True;TrustServerCertificate=True;";

        private DataTable booksTable = new DataTable();
        private DataTable membersTable = new DataTable();

        private void frmBorrows_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadMembers();
        }
        private void LoadBooks()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var adapter = new SqlDataAdapter(
                    "SELECT book_id, title, author, genre, available FROM books", conn);
                booksTable.Clear();
                adapter.Fill(booksTable);
                dgvBooks.DataSource = booksTable;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load books: " + ex.Message);
            }
        }
        private void LoadMembers()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var adapter = new SqlDataAdapter(
                    "SELECT member_id, name, email FROM members", conn);
                membersTable.Clear();
                adapter.Fill(membersTable);
                dgvMembers.DataSource = membersTable;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load members: " + ex.Message);
            }
        }

        private void txtSearchBooks_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            txtBookId.Text = dgvBooks.CurrentRow.Cells["book_id"].Value.ToString();
            txtBookTitle.Text = dgvBooks.CurrentRow.Cells["title"].Value.ToString();
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow == null) return;

            txtMemberId.Text = dgvMembers.CurrentRow.Cells["member_id"].Value.ToString();
            txtMemberName.Text = dgvMembers.CurrentRow.Cells["name"].Value.ToString();
        }

        private void btnLogBorrow_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null || dgvMembers.CurrentRow == null)
            {
                MessageBox.Show("Please select a book and a member.");
                return;
            }

            object availableValue = dgvBooks.CurrentRow.Cells["available"].Value;
            bool isAvailable = availableValue != DBNull.Value && (bool)availableValue;

            if (!isAvailable)
            {
                MessageBox.Show("This book is already borrowed and cannot be borrowed again.");
                return;
            }

            if (dtpDueDate.Value.Date < dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("The due date cannot be before the borrow date.");
                return;
            }

            int bookId = Convert.ToInt32(txtBookId.Text);
            int memberId = Convert.ToInt32(txtMemberId.Text);

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();
                using var transaction = conn.BeginTransaction();

                using var insertCmd = new SqlCommand(
                    "INSERT INTO borrowrecords (book_id, member_id, borrow_date, due_date) " +
                    "VALUES (@bookId, @memberId, @borrowDate, @dueDate)", conn, transaction);
                insertCmd.Parameters.AddWithValue("@bookId", bookId);
                insertCmd.Parameters.AddWithValue("@memberId", memberId);
                insertCmd.Parameters.AddWithValue("@borrowDate", dtpBorrowDate.Value.Date);
                insertCmd.Parameters.AddWithValue("@dueDate", dtpDueDate.Value.Date);
                insertCmd.ExecuteNonQuery();

                using var updateCmd = new SqlCommand(
                    "UPDATE books SET available = 0 WHERE book_id = @bookId", conn, transaction);
                updateCmd.Parameters.AddWithValue("@bookId", bookId);
                updateCmd.ExecuteNonQuery();

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not log the borrow: " + ex.Message);
                return;
            }

            LoadBooks();
            MessageBox.Show("Borrow logged successfully.");
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            using var returnsForm = new frmReturns();
            returnsForm.ShowDialog();
            LoadBooks();
        }
    }
}
