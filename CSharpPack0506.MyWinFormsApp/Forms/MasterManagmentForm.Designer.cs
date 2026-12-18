namespace CSharpPack0506.MyWinFormsApp.Forms
{
    partial class MasterManagmentForm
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
            firstNameTextBox = new TextBox();
            label1 = new Label();
            lastNameTextBox = new TextBox();
            label2 = new Label();
            mobileTextBox = new TextBox();
            label3 = new Label();
            nationalCodeTextBox = new TextBox();
            label4 = new Label();
            birthDateTimePicker = new DateTimePicker();
            label5 = new Label();
            cardTextBox = new TextBox();
            label6 = new Label();
            searchMasterButton = new Button();
            createMasterButton = new Button();
            updateMasterButton = new Button();
            deleteMasterButton = new Button();
            softDeleteMasterButton = new Button();
            showByMockButton = new Button();
            masterDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)masterDataGridView).BeginInit();
            SuspendLayout();
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(74, 15);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(220, 27);
            firstNameTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 15);
            label1.Name = "label1";
            label1.Size = new Size(34, 20);
            label1.TabIndex = 0;
            label1.Text = "نام: ";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(133, 59);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(161, 27);
            lastNameTextBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 59);
            label2.Name = "label2";
            label2.Size = new Size(93, 20);
            label2.TabIndex = 2;
            label2.Text = "نام خانوادگی:";
            // 
            // mobileTextBox
            // 
            mobileTextBox.Location = new Point(133, 98);
            mobileTextBox.Name = "mobileTextBox";
            mobileTextBox.Size = new Size(161, 27);
            mobileTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 98);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 4;
            label3.Text = "شماره موبایل: ";
            // 
            // nationalCodeTextBox
            // 
            nationalCodeTextBox.Location = new Point(89, 131);
            nationalCodeTextBox.Name = "nationalCodeTextBox";
            nationalCodeTextBox.Size = new Size(205, 27);
            nationalCodeTextBox.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 131);
            label4.Name = "label4";
            label4.Size = new Size(59, 20);
            label4.TabIndex = 6;
            label4.Text = "کدملی: ";
            // 
            // birthDateTimePicker
            // 
            birthDateTimePicker.Location = new Point(89, 164);
            birthDateTimePicker.Name = "birthDateTimePicker";
            birthDateTimePicker.Size = new Size(205, 27);
            birthDateTimePicker.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 164);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 8;
            label5.Text = "تاریخ تولد:";
            // 
            // cardTextBox
            // 
            cardTextBox.Location = new Point(89, 197);
            cardTextBox.Name = "cardTextBox";
            cardTextBox.Size = new Size(205, 27);
            cardTextBox.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 197);
            label6.Name = "label6";
            label6.Size = new Size(59, 20);
            label6.TabIndex = 10;
            label6.Text = "کارت: ";
            // 
            // searchMasterButton
            // 
            searchMasterButton.Location = new Point(34, 238);
            searchMasterButton.Name = "searchMasterButton";
            searchMasterButton.Size = new Size(260, 41);
            searchMasterButton.TabIndex = 12;
            searchMasterButton.Text = "جستجو استاد";
            searchMasterButton.UseVisualStyleBackColor = true;
            searchMasterButton.Click += searchMasterButton_Click;
            // 
            // createMasterButton
            // 
            createMasterButton.Location = new Point(34, 285);
            createMasterButton.Name = "createMasterButton";
            createMasterButton.Size = new Size(260, 41);
            createMasterButton.TabIndex = 13;
            createMasterButton.Text = "ایجاد استاد";
            createMasterButton.UseVisualStyleBackColor = true;
            createMasterButton.Click += createMasterButton_Click;
            // 
            // updateMasterButton
            // 
            updateMasterButton.Location = new Point(34, 332);
            updateMasterButton.Name = "updateMasterButton";
            updateMasterButton.Size = new Size(260, 41);
            updateMasterButton.TabIndex = 14;
            updateMasterButton.Text = "ویرایش استاد";
            updateMasterButton.UseVisualStyleBackColor = true;
            updateMasterButton.Click += updateMasterButton_Click;
            // 
            // deleteMasterButton
            // 
            deleteMasterButton.Location = new Point(34, 379);
            deleteMasterButton.Name = "deleteMasterButton";
            deleteMasterButton.Size = new Size(260, 41);
            deleteMasterButton.TabIndex = 15;
            deleteMasterButton.Text = "حذف استاد(فیزیکی)";
            deleteMasterButton.UseVisualStyleBackColor = true;
            deleteMasterButton.Click += deleteMasterButton_Click;
            // 
            // softDeleteMasterButton
            // 
            softDeleteMasterButton.Location = new Point(34, 426);
            softDeleteMasterButton.Name = "softDeleteMasterButton";
            softDeleteMasterButton.Size = new Size(260, 41);
            softDeleteMasterButton.TabIndex = 16;
            softDeleteMasterButton.Text = "حذف استاد(منطقی)";
            softDeleteMasterButton.UseVisualStyleBackColor = true;
            softDeleteMasterButton.Click += softDeleteMasterButton_Click;
            // 
            // showByMockButton
            // 
            showByMockButton.Location = new Point(34, 473);
            showByMockButton.Name = "showByMockButton";
            showByMockButton.Size = new Size(260, 41);
            showByMockButton.TabIndex = 17;
            showByMockButton.Text = "نمایش داده ماک";
            showByMockButton.UseVisualStyleBackColor = true;
            showByMockButton.Click += showByMockButton_Click;
            // 
            // masterDataGridView
            // 
            masterDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            masterDataGridView.Location = new Point(308, 18);
            masterDataGridView.Name = "masterDataGridView";
            masterDataGridView.RowHeadersWidth = 51;
            masterDataGridView.Size = new Size(821, 493);
            masterDataGridView.TabIndex = 18;
            masterDataGridView.CellClick += masterDataGridView_CellClick;
            // 
            // MasterManagmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 523);
            Controls.Add(showByMockButton);
            Controls.Add(softDeleteMasterButton);
            Controls.Add(deleteMasterButton);
            Controls.Add(updateMasterButton);
            Controls.Add(createMasterButton);
            Controls.Add(searchMasterButton);
            Controls.Add(label6);
            Controls.Add(cardTextBox);
            Controls.Add(label5);
            Controls.Add(birthDateTimePicker);
            Controls.Add(label4);
            Controls.Add(nationalCodeTextBox);
            Controls.Add(label3);
            Controls.Add(mobileTextBox);
            Controls.Add(label2);
            Controls.Add(lastNameTextBox);
            Controls.Add(label1);
            Controls.Add(firstNameTextBox);
            Controls.Add(masterDataGridView);
            Name = "MasterManagmentForm";
            Text = "MasterManagmentForm";
            ((System.ComponentModel.ISupportInitialize)masterDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox firstNameTextBox;
        private Label label1;
        private Label label2;
        private TextBox lastNameTextBox;
        private Label label3;
        private TextBox mobileTextBox;
        private TextBox nationalCodeTextBox;
        private Label label4;
        private DateTimePicker birthDateTimePicker;
        private Label label5;
        private TextBox cardTextBox;
        private Label label6;
        private Button searchMasterButton;
        private Button createMasterButton;
        private Button updateMasterButton;
        private Button deleteMasterButton;
        private Button softDeleteMasterButton;
        private Button showByMockButton;
        private DataGridView masterDataGridView;
    }
}