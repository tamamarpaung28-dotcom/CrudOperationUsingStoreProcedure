namespace CrudOperationUsingStoreProcedure
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtempid = new TextBox();
            txtempname = new TextBox();
            txtempsalary = new TextBox();
            txtempcity = new TextBox();
            btnFind = new Button();
            Btnsave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 25);
            label1.Name = "label1";
            label1.Size = new Size(132, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter Employee ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(83, 61);
            label2.Name = "label2";
            label2.Size = new Size(157, 20);
            label2.TabIndex = 1;
            label2.Text = "Enter Employee Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(83, 98);
            label3.Name = "label3";
            label3.Size = new Size(157, 20);
            label3.TabIndex = 2;
            label3.Text = "Enter Employee Salary";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(83, 136);
            label4.Name = "label4";
            label4.Size = new Size(142, 20);
            label4.TabIndex = 3;
            label4.Text = "Enter Employee City";
            // 
            // txtempid
            // 
            txtempid.Location = new Point(325, 18);
            txtempid.Name = "txtempid";
            txtempid.Size = new Size(175, 27);
            txtempid.TabIndex = 4;
            // 
            // txtempname
            // 
            txtempname.Location = new Point(325, 54);
            txtempname.Name = "txtempname";
            txtempname.Size = new Size(327, 27);
            txtempname.TabIndex = 5;
            // 
            // txtempsalary
            // 
            txtempsalary.Location = new Point(325, 91);
            txtempsalary.Name = "txtempsalary";
            txtempsalary.Size = new Size(327, 27);
            txtempname.TabIndex = 6;
            // 
            // txtempcity
            // 
            txtempcity.Location = new Point(325, 129);
            txtempcity.Name = "txtempcity";
            txtempcity.Size = new Size(327, 27);
            txtempcity.TabIndex = 7;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(526, 16);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(146, 29);
            btnFind.TabIndex = 8;
            btnFind.Text = "Find Employee";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += Btnfind_Click;
            // 
            // Btnsave
            // 
            Btnsave.Location = new Point(86, 190);
            Btnsave.Name = "Btnsave";
            Btnsave.Size = new Size(154, 29);
            Btnsave.TabIndex = 9;
            Btnsave.Text = "Save";
            Btnsave.UseVisualStyleBackColor = true;
            Btnsave.Click += Btnsave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(304, 190);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(157, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(501, 190);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(171, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-2, 234);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(801, 195);
            dataGridView1.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(Btnsave);
            Controls.Add(btnFind);
            Controls.Add(txtempcity);
            Controls.Add(txtempsalary);
            Controls.Add(txtempname);
            Controls.Add(txtempid);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Crud Operation Using Store Procedure";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtempid;
        private TextBox txtempname;
        private TextBox txtempsalary;
        private TextBox txtempcity;
        private Button btnFind;
        private Button Btnsave;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dataGridView1;
    }
}