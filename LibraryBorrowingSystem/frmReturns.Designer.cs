namespace LibraryBorrowingSystem
{
    partial class frmReturns
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMembersList = new Label();
            txtSearchMembers = new TextBox();
            dgvMembers = new DataGridView();
            lblMemberId = new Label();
            txtMemberId = new TextBox();
            lblMemberName = new Label();
            txtMemberName = new TextBox();
            dgvBorrowRecords = new DataGridView();
            lblRecordId = new Label();
            txtRecordId = new TextBox();
            lblBookId = new Label();
            txtBookId = new TextBox();
            lblBookTitle = new Label();
            txtBookTitle = new TextBox();
            lblReturnDate = new Label();
            lblTotalFines = new Label();
            dtpReturnDate = new DateTimePicker();
            btnLogReturn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecords).BeginInit();
            SuspendLayout();
            // 
            // lblMembersList
            // 
            lblMembersList.AutoSize = true;
            lblMembersList.Location = new Point(70, 68);
            lblMembersList.Name = "lblMembersList";
            lblMembersList.Size = new Size(97, 20);
            lblMembersList.TabIndex = 0;
            lblMembersList.Text = "Members List";
            // 
            // txtSearchMembers
            // 
            txtSearchMembers.Location = new Point(57, 109);
            txtSearchMembers.Name = "txtSearchMembers";
            txtSearchMembers.PlaceholderText = "Search Members";
            txtSearchMembers.Size = new Size(125, 27);
            txtSearchMembers.TabIndex = 1;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(12, 173);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersWidth = 51;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(300, 188);
            dgvMembers.TabIndex = 2;
            dgvMembers.SelectionChanged += dgvMembers_SelectionChanged;
            // 
            // lblMemberId
            // 
            lblMemberId.AutoSize = true;
            lblMemberId.Location = new Point(407, 68);
            lblMemberId.Name = "lblMemberId";
            lblMemberId.Size = new Size(84, 20);
            lblMemberId.TabIndex = 3;
            lblMemberId.Text = "Member ID";
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(389, 109);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.ReadOnly = true;
            txtMemberId.Size = new Size(125, 27);
            txtMemberId.TabIndex = 4;
            // 
            // lblMemberName
            // 
            lblMemberName.AutoSize = true;
            lblMemberName.Location = new Point(661, 68);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(49, 20);
            lblMemberName.TabIndex = 5;
            lblMemberName.Text = "Name";
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(624, 109);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.ReadOnly = true;
            txtMemberName.Size = new Size(125, 27);
            txtMemberName.TabIndex = 6;
            // 
            // dgvBorrowRecords
            // 
            dgvBorrowRecords.AllowUserToAddRows = false;
            dgvBorrowRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowRecords.Location = new Point(421, 173);
            dgvBorrowRecords.Name = "dgvBorrowRecords";
            dgvBorrowRecords.ReadOnly = true;
            dgvBorrowRecords.RowHeadersWidth = 51;
            dgvBorrowRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowRecords.Size = new Size(300, 188);
            dgvBorrowRecords.TabIndex = 7;
            dgvBorrowRecords.SelectionChanged += dgvBorrowRecords_SelectionChanged;
            // 
            // lblRecordId
            // 
            lblRecordId.AutoSize = true;
            lblRecordId.Location = new Point(57, 407);
            lblRecordId.Name = "lblRecordId";
            lblRecordId.Size = new Size(75, 20);
            lblRecordId.TabIndex = 8;
            lblRecordId.Text = "Record ID";
            // 
            // txtRecordId
            // 
            txtRecordId.Location = new Point(57, 444);
            txtRecordId.Name = "txtRecordId";
            txtRecordId.ReadOnly = true;
            txtRecordId.Size = new Size(125, 27);
            txtRecordId.TabIndex = 9;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(389, 407);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(62, 20);
            lblBookId.TabIndex = 10;
            lblBookId.Text = "Book ID";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(389, 444);
            txtBookId.Name = "txtBookId";
            txtBookId.ReadOnly = true;
            txtBookId.Size = new Size(125, 27);
            txtBookId.TabIndex = 11;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Location = new Point(660, 407);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(76, 20);
            lblBookTitle.TabIndex = 12;
            lblBookTitle.Text = "Book Title";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(624, 444);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.ReadOnly = true;
            txtBookTitle.Size = new Size(125, 27);
            txtBookTitle.TabIndex = 13;
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Location = new Point(253, 531);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(88, 20);
            lblReturnDate.TabIndex = 14;
            lblReturnDate.Text = "Return Date";
            // 
            // lblTotalFines
            // 
            lblTotalFines.AutoSize = true;
            lblTotalFines.Location = new Point(543, 531);
            lblTotalFines.Name = "lblTotalFines";
            lblTotalFines.Size = new Size(142, 20);
            lblTotalFines.TabIndex = 15;
            lblTotalFines.Text = "Total fines owed: R0";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Location = new Point(181, 571);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(250, 27);
            dtpReturnDate.TabIndex = 16;
            // 
            // btnLogReturn
            // 
            btnLogReturn.Location = new Point(566, 569);
            btnLogReturn.Name = "btnLogReturn";
            btnLogReturn.Size = new Size(94, 29);
            btnLogReturn.TabIndex = 17;
            btnLogReturn.Text = "Log Return";
            btnLogReturn.UseVisualStyleBackColor = true;
            btnLogReturn.Click += btnLogReturn_Click;
            // 
            // frmReturns
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1271, 696);
            Controls.Add(btnLogReturn);
            Controls.Add(dtpReturnDate);
            Controls.Add(lblTotalFines);
            Controls.Add(lblReturnDate);
            Controls.Add(txtBookTitle);
            Controls.Add(lblBookTitle);
            Controls.Add(txtBookId);
            Controls.Add(lblBookId);
            Controls.Add(txtRecordId);
            Controls.Add(lblRecordId);
            Controls.Add(dgvBorrowRecords);
            Controls.Add(txtMemberName);
            Controls.Add(lblMemberName);
            Controls.Add(txtMemberId);
            Controls.Add(lblMemberId);
            Controls.Add(dgvMembers);
            Controls.Add(txtSearchMembers);
            Controls.Add(lblMembersList);
            Name = "frmReturns";
            Text = "Nqobile Skhotha October 2026";
            Load += frmReturns_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMembersList;
        private TextBox txtSearchMembers;
        private DataGridView dgvMembers;
        private Label lblMemberId;
        private TextBox txtMemberId;
        private Label lblMemberName;
        private TextBox txtMemberName;
        private DataGridView dgvBorrowRecords;
        private Label lblRecordId;
        private TextBox txtRecordId;
        private Label lblBookId;
        private TextBox txtBookId;
        private Label lblBookTitle;
        private TextBox txtBookTitle;
        private Label lblReturnDate;
        private Label lblTotalFines;
        private DateTimePicker dtpReturnDate;
        private Button btnLogReturn;
    }
}