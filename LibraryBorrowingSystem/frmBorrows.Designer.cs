namespace LibraryBorrowingSystem
{
    partial class frmBorrows
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBooksList = new Label();
            txtSearchBooks = new TextBox();
            dgvBooks = new DataGridView();
            lblMembersList = new Label();
            txtSearchMembers = new TextBox();
            btnManage = new Button();
            dgvMembers = new DataGridView();
            lblBookId = new Label();
            txtBookId = new TextBox();
            lblBookTitle = new Label();
            txtBookTitle = new TextBox();
            lblMemberId = new Label();
            txtMemberId = new TextBox();
            lblMemberName = new Label();
            txtMemberName = new TextBox();
            lblBorrowDate = new Label();
            dtpBorrowDate = new DateTimePicker();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            btnLogBorrow = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // lblBooksList
            // 
            lblBooksList.AutoSize = true;
            lblBooksList.Location = new Point(156, 9);
            lblBooksList.Name = "lblBooksList";
            lblBooksList.Size = new Size(75, 20);
            lblBooksList.TabIndex = 0;
            lblBooksList.Text = "Books List";
            // 
            // txtSearchBooks
            // 
            txtSearchBooks.Location = new Point(90, 42);
            txtSearchBooks.Name = "txtSearchBooks";
            txtSearchBooks.PlaceholderText = "Search Books";
            txtSearchBooks.Size = new Size(213, 27);
            txtSearchBooks.TabIndex = 1;
            txtSearchBooks.TextChanged += txtSearchBooks_TextChanged;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(33, 90);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(343, 188);
            dgvBooks.TabIndex = 2;
            dgvBooks.CellContentClick += dgvBooks_CellContentClick;
            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
            // 
            // lblMembersList
            // 
            lblMembersList.AutoSize = true;
            lblMembersList.Location = new Point(676, 9);
            lblMembersList.Name = "lblMembersList";
            lblMembersList.Size = new Size(97, 20);
            lblMembersList.TabIndex = 3;
            lblMembersList.Text = "Members List";
            // 
            // txtSearchMembers
            // 
            txtSearchMembers.Location = new Point(587, 42);
            txtSearchMembers.Name = "txtSearchMembers";
            txtSearchMembers.PlaceholderText = "Search Members";
            txtSearchMembers.Size = new Size(255, 27);
            txtSearchMembers.TabIndex = 4;
            // 
            // btnManage
            // 
            btnManage.Location = new Point(895, 40);
            btnManage.Name = "btnManage";
            btnManage.Size = new Size(94, 29);
            btnManage.TabIndex = 5;
            btnManage.Text = "Manage";
            btnManage.UseVisualStyleBackColor = true;
            btnManage.Click += btnManage_Click;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(517, 90);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersWidth = 51;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(371, 188);
            dgvMembers.TabIndex = 6;
            dgvMembers.SelectionChanged += dgvMembers_SelectionChanged;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(156, 295);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(43, 20);
            lblBookId.TabIndex = 7;
            lblBookId.Text = "Book";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(90, 335);
            txtBookId.Name = "txtBookId";
            txtBookId.ReadOnly = true;
            txtBookId.Size = new Size(213, 27);
            txtBookId.TabIndex = 8;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Location = new Point(676, 295);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(38, 20);
            lblBookTitle.TabIndex = 9;
            lblBookTitle.Text = "Title";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(577, 335);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.ReadOnly = true;
            txtBookTitle.Size = new Size(255, 27);
            txtBookTitle.TabIndex = 10;
            // 
            // lblMemberId
            // 
            lblMemberId.AutoSize = true;
            lblMemberId.Location = new Point(156, 386);
            lblMemberId.Name = "lblMemberId";
            lblMemberId.Size = new Size(65, 20);
            lblMemberId.TabIndex = 11;
            lblMemberId.Text = "Member";
            lblMemberId.Click += label1_Click;
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(90, 434);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.ReadOnly = true;
            txtMemberId.Size = new Size(213, 27);
            txtMemberId.TabIndex = 12;
            // 
            // lblMemberName
            // 
            lblMemberName.AutoSize = true;
            lblMemberName.Location = new Point(665, 386);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(49, 20);
            lblMemberName.TabIndex = 13;
            lblMemberName.Text = "Name";
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(577, 434);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.ReadOnly = true;
            txtMemberName.Size = new Size(255, 27);
            txtMemberName.TabIndex = 14;
            // 
            // lblBorrowDate
            // 
            lblBorrowDate.AutoSize = true;
            lblBorrowDate.Location = new Point(399, 486);
            lblBorrowDate.Name = "lblBorrowDate";
            lblBorrowDate.Size = new Size(93, 20);
            lblBorrowDate.TabIndex = 15;
            lblBorrowDate.Text = "Borrow Date";
            // 
            // dtpBorrowDate
            // 
            dtpBorrowDate.Location = new Point(339, 518);
            dtpBorrowDate.Name = "dtpBorrowDate";
            dtpBorrowDate.Size = new Size(250, 27);
            dtpBorrowDate.TabIndex = 16;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(420, 548);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(72, 20);
            lblDueDate.TabIndex = 17;
            lblDueDate.Text = "Due Date";
            // 
            // dtpDueDate
            // 
            dtpDueDate.Location = new Point(339, 571);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(250, 27);
            dtpDueDate.TabIndex = 18;
            // 
            // btnLogBorrow
            // 
            btnLogBorrow.Location = new Point(399, 633);
            btnLogBorrow.Name = "btnLogBorrow";
            btnLogBorrow.Size = new Size(94, 29);
            btnLogBorrow.TabIndex = 19;
            btnLogBorrow.Text = "Log Borrow";
            btnLogBorrow.UseVisualStyleBackColor = true;
            btnLogBorrow.Click += btnLogBorrow_Click;
            // 
            // frmBorrows
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1001, 752);
            Controls.Add(btnLogBorrow);
            Controls.Add(dtpDueDate);
            Controls.Add(lblDueDate);
            Controls.Add(dtpBorrowDate);
            Controls.Add(lblBorrowDate);
            Controls.Add(txtMemberName);
            Controls.Add(lblMemberName);
            Controls.Add(txtMemberId);
            Controls.Add(lblMemberId);
            Controls.Add(txtBookTitle);
            Controls.Add(lblBookTitle);
            Controls.Add(txtBookId);
            Controls.Add(lblBookId);
            Controls.Add(dgvMembers);
            Controls.Add(btnManage);
            Controls.Add(txtSearchMembers);
            Controls.Add(lblMembersList);
            Controls.Add(dgvBooks);
            Controls.Add(txtSearchBooks);
            Controls.Add(lblBooksList);
            Name = "frmBorrows";
            Text = "Library Borrowing System";
            Load += frmBorrows_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBooksList;
        private TextBox txtSearchBooks;
        private DataGridView dgvBooks;
        private Label lblMembersList;
        private TextBox txtSearchMembers;
        private Button btnManage;
        private DataGridView dgvMembers;
        private Label lblBookId;
        private TextBox txtBookId;
        private Label lblBookTitle;
        private TextBox txtBookTitle;
        private Label lblMemberId;
        private TextBox txtMemberId;
        private Label lblMemberName;
        private TextBox txtMemberName;
        private Label lblBorrowDate;
        private DateTimePicker dtpBorrowDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Button btnLogBorrow;
    }
}
