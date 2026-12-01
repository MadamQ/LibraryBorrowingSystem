using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryBorrowingSystem
{
    public partial class frmReturns : Form
    {
        public frmReturns()
        {
            InitializeComponent();
        }
        private const string ConnectionString =
            "Server=localhost;Database=library;Trusted_Connection=True;TrustServerCertificate=True;";

        private DataTable membersTable = new DataTable();
        private DataTable recordsTable = new DataTable();
        private void frmReturns_Load(object sender, EventArgs e)
        {
            LoadMembers();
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

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow == null) return;

            txtMemberId.Text = dgvMembers.CurrentRow.Cells["member_id"].Value.ToString();
            txtMemberName.Text = dgvMembers.CurrentRow.Cells["name"].Value.ToString();

            LoadRecords(Convert.ToInt32(txtMemberId.Text));
        }

        private void LoadRecords(int memberId)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var adapter = new SqlDataAdapter(
                    "SELECT br.transaction_id AS id, b.book_id, b.title, " +
                    "br.borrow_date, br.due_date, br.return_date " +
                    "FROM borrowrecords br " +
                    "INNER JOIN books b ON br.book_id = b.book_id " +
                    "WHERE br.member_id = @memberId", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@memberId", memberId);
                recordsTable.Clear();
                adapter.Fill(recordsTable);
                dgvBorrowRecords.DataSource = recordsTable;
                recordsTable.Clear();
                adapter.Fill(recordsTable);
                dgvBorrowRecords.DataSource = recordsTable;
                CalculateFines();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load borrow records: " + ex.Message);
            }
        }

        private void dgvBorrowRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBorrowRecords.CurrentRow == null) return;

            txtRecordId.Text = dgvBorrowRecords.CurrentRow.Cells["id"].Value.ToString();
            txtBookId.Text = dgvBorrowRecords.CurrentRow.Cells["book_id"].Value.ToString();
            txtBookTitle.Text = dgvBorrowRecords.CurrentRow.Cells["title"].Value.ToString();
        }

        private void CalculateFines()
        {
            int total = 0;

            foreach (DataRow row in recordsTable.Rows)
            {
                if (row["return_date"] == DBNull.Value)
                {
                    DateTime due = Convert.ToDateTime(row["due_date"]);
                    int daysLate = (DateTime.Today - due.Date).Days;

                    if (daysLate > 0)
                    {
                        total += daysLate * 5;
                    }
                }
            }

            lblTotalFines.Text = "Total fines owed: R" + total;
        }

        private void btnLogReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrowRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a borrow record.");
                return;
            }

            if (dgvBorrowRecords.CurrentRow.Cells["return_date"].Value != DBNull.Value)
            {
                MessageBox.Show("This book has already been returned.");
                return;
            }

            int recordId = Convert.ToInt32(txtRecordId.Text);
            int bookId = Convert.ToInt32(txtBookId.Text);
            int memberId = Convert.ToInt32(txtMemberId.Text);

            DateTime borrowDate = Convert.ToDateTime(
                dgvBorrowRecords.CurrentRow.Cells["borrow_date"].Value);

            if (dtpReturnDate.Value.Date < borrowDate.Date)
            {
                MessageBox.Show("The return date cannot be before the borrow date.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();
                using var transaction = conn.BeginTransaction();

                using var returnCmd = new SqlCommand(
                    "UPDATE borrowrecords SET return_date = @returnDate " +
                    "WHERE transaction_id = @recordId", conn, transaction);
                returnCmd.Parameters.AddWithValue("@returnDate", dtpReturnDate.Value.Date);
                returnCmd.Parameters.AddWithValue("@recordId", recordId);
                returnCmd.ExecuteNonQuery();

                using var availCmd = new SqlCommand(
                    "UPDATE books SET available = 1 WHERE book_id = @bookId", conn, transaction);
                availCmd.Parameters.AddWithValue("@bookId", bookId);
                availCmd.ExecuteNonQuery();

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not log the return: " + ex.Message);
                return;
            }

            LoadRecords(memberId);
            MessageBox.Show("Return logged successfully.");
        }
    }
}
