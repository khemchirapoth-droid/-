using โปรแกรมบันท_กการจองห้องประชุม;

namespace โปรแกรมบันท_กการจองห้องประชุม
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblBookingID;
        private TextBox txtBookingID;
        private Label lblRoom;
        private TextBox txtRoom;
        private Label lblBooker;
        private TextBox txtBooker;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblPurpose;
        private TextBox txtPurpose;

        private DataGridView dgvBookings;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblBookingID = new Label();
            txtBookingID = new TextBox();
            lblRoom = new Label();
            txtRoom = new TextBox();
            lblBooker = new Label();
            txtBooker = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblPurpose = new Label();
            txtPurpose = new TextBox();
            dgvBookings = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colRoom = new DataGridViewTextBoxColumn();
            colBooker = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            colEnd = new DataGridViewTextBoxColumn();
            colPurpose = new DataGridViewTextBoxColumn();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(198, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Meeting Room Bookings";
            // 
            // lblBookingID
            // 
            lblBookingID.AutoSize = true;
            lblBookingID.Location = new Point(20, 50);
            lblBookingID.Name = "lblBookingID";
            lblBookingID.Size = new Size(62, 15);
            lblBookingID.TabIndex = 1;
            lblBookingID.Text = "BookingID";
            // 
            // txtBookingID
            // 
            txtBookingID.Location = new Point(110, 46);
            txtBookingID.Name = "txtBookingID";
            txtBookingID.ReadOnly = true;
            txtBookingID.Size = new Size(150, 23);
            txtBookingID.TabIndex = 2;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(20, 80);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(71, 15);
            lblRoom.TabIndex = 3;
            lblRoom.Text = "RoomName";
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(110, 76);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(200, 23);
            txtRoom.TabIndex = 4;
            // 
            // lblBooker
            // 
            lblBooker.AutoSize = true;
            lblBooker.Location = new Point(20, 110);
            lblBooker.Name = "lblBooker";
            lblBooker.Size = new Size(76, 15);
            lblBooker.TabIndex = 5;
            lblBooker.Text = "BookerName";
            // 
            // txtBooker
            // 
            txtBooker.Location = new Point(110, 106);
            txtBooker.Name = "txtBooker";
            txtBooker.Size = new Size(200, 23);
            txtBooker.TabIndex = 6;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 140);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(31, 15);
            lblDate.TabIndex = 7;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(110, 136);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 8;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(20, 170);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(57, 15);
            lblStart.TabIndex = 9;
            lblStart.Text = "StartTime";
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Time;
            dtpStart.Location = new Point(110, 166);
            dtpStart.Name = "dtpStart";
            dtpStart.ShowUpDown = true;
            dtpStart.Size = new Size(200, 23);
            dtpStart.TabIndex = 10;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(20, 200);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(53, 15);
            lblEnd.TabIndex = 11;
            lblEnd.Text = "EndTime";
            // 
            // dtpEnd
            // 
            dtpEnd.Format = DateTimePickerFormat.Time;
            dtpEnd.Location = new Point(110, 196);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.ShowUpDown = true;
            dtpEnd.Size = new Size(200, 23);
            dtpEnd.TabIndex = 12;
            // 
            // lblPurpose
            // 
            lblPurpose.AutoSize = true;
            lblPurpose.Location = new Point(20, 230);
            lblPurpose.Name = "lblPurpose";
            lblPurpose.Size = new Size(50, 15);
            lblPurpose.TabIndex = 13;
            lblPurpose.Text = "Purpose";
            // 
            // txtPurpose
            // 
            txtPurpose.Location = new Point(110, 226);
            txtPurpose.Multiline = true;
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(300, 60);
            txtPurpose.TabIndex = 14;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AllowUserToDeleteRows = false;
            dgvBookings.Columns.AddRange(new DataGridViewColumn[] { colId, colRoom, colBooker, colDate, colStart, colEnd, colPurpose });
            dgvBookings.Location = new Point(428, 31);
            dgvBookings.MultiSelect = false;
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(450, 420);
            dgvBookings.TabIndex = 18;
            // 
            // colId
            // 
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colRoom
            // 
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colBooker
            // 
            colBooker.Name = "colBooker";
            colBooker.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colStart
            // 
            colStart.Name = "colStart";
            colStart.ReadOnly = true;
            // 
            // colEnd
            // 
            colEnd.Name = "colEnd";
            colEnd.ReadOnly = true;
            // 
            // colPurpose
            // 
            colPurpose.Name = "colPurpose";
            colPurpose.ReadOnly = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(0, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 15;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(0, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 16;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(0, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 17;
            // 
            // Form1
            // 
            ClientSize = new Size(900, 560);
            Controls.Add(lblTitle);
            Controls.Add(lblBookingID);
            Controls.Add(txtBookingID);
            Controls.Add(lblRoom);
            Controls.Add(txtRoom);
            Controls.Add(lblBooker);
            Controls.Add(txtBooker);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblStart);
            Controls.Add(dtpStart);
            Controls.Add(lblEnd);
            Controls.Add(dtpEnd);
            Controls.Add(lblPurpose);
            Controls.Add(txtPurpose);
            Controls.Add(btnSave);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(dgvBookings);
            Name = "Form1";
            Text = "Booking Manager";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRoom;
        private DataGridViewTextBoxColumn colBooker;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colStart;
        private DataGridViewTextBoxColumn colEnd;
        private DataGridViewTextBoxColumn colPurpose;
    }
}