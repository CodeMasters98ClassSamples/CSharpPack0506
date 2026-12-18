using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CSharpPack0506.MyWinFormsApp.Forms
{
    public partial class MasterManagmentForm : Form
    {
        // Selected master for the Update/Delete operations (bound from the grid).
        private int? selectedMasterId;

        public MasterManagmentForm()
        {
            InitializeComponent();
        }

        private void createMasterButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(mobileTextBox.Text) ||
                string.IsNullOrWhiteSpace(nationalCodeTextBox.Text))
            {
                MessageBox.Show("لطفا اطلاعات را به صورت کامل وارد نمایید.");
                return;
            }

            // The Master business service is not implemented yet; this form file only contains the CRUD UI elements.
            MessageBox.Show("ثبت استاد در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
            ResetForm();
        }

        private void searchMasterButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(firstNameTextBox.Text) &&
                string.IsNullOrEmpty(lastNameTextBox.Text) &&
                string.IsNullOrEmpty(mobileTextBox.Text))
            {
                MessageBox.Show("لطفا حداقل یکی از فیلدهای نام یا نام خانوادگی یا شماره همراه را پر نمایید.");
                return;
            }

            // Search service is not implemented yet; only the UI inputs are in place.
            MessageBox.Show("جستجوی استاد در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
        }

        private void masterDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row clicks
            if (e.RowIndex >= 0)
            {
                var row = masterDataGridView.Rows[e.RowIndex];

                // Access the ID from the row's data
                object? idValue = row.Cells["Id"].Value;
                if (idValue is null)
                {
                    return;
                }

                int id = Convert.ToInt32(idValue);
                selectedMasterId = id;

                firstNameTextBox.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
                lastNameTextBox.Text = row.Cells["LastName"].Value?.ToString() ?? string.Empty;
                mobileTextBox.Text = row.Cells["MobileNumber"].Value?.ToString() ?? string.Empty;
                nationalCodeTextBox.Text = row.Cells["NationalCode"].Value?.ToString() ?? string.Empty;
                cardTextBox.Text = row.Cells["Card"].Value?.ToString() ?? string.Empty;

                object? birthDateValue = row.Cells["BirthDate"].Value;
                if (birthDateValue is null || birthDateValue == DBNull.Value)
                {
                    birthDateTimePicker.Value = DateTime.Now;
                }
                else
                {
                    DateTime birthDate = Convert.ToDateTime(birthDateValue);
                    birthDateTimePicker.Value = birthDate == DateTime.MinValue ? DateTime.Now : birthDate;
                }
            }
        }

        private void updateMasterButton_Click(object sender, EventArgs e)
        {
            if (selectedMasterId is null)
            {
                MessageBox.Show("لطفا استادی را جهت ویرایش انتخاب نمایید.");
                return;
            }

            // Update service is not implemented yet; only the UI inputs are in place.
            MessageBox.Show("ویرایش استاد در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
            ResetForm();
        }

        private void deleteMasterButton_Click(object sender, EventArgs e)
        {
            if (selectedMasterId is null)
            {
                MessageBox.Show("لطفا استادی را جهت حذف انتخاب نمایید.");
                return;
            }

            // Delete service is not implemented yet; only the UI inputs are in place.
            MessageBox.Show("حذف استاد در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
            ResetForm();
        }

        private void softDeleteMasterButton_Click(object sender, EventArgs e)
        {
            if (selectedMasterId is null)
            {
                MessageBox.Show("لطفا استادی را جهت حذف انتخاب نمایید.");
                return;
            }

            // Soft delete service is not implemented yet; only the UI inputs are in place.
            MessageBox.Show("حذف استاد در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
            ResetForm();
        }

        private void showByMockButton_Click(object sender, EventArgs e)
        {
            // Mock data service is not implemented yet; the button is wired for the UI only.
            MessageBox.Show("نمایش داده ماک در دسترس نیست. منطق کسب و کار استاد پیاده سازی نشده است.");
        }

        private void ResetForm()
        {
            selectedMasterId = null;

            firstNameTextBox.Text = string.Empty;
            lastNameTextBox.Text = string.Empty;
            mobileTextBox.Text = string.Empty;
            nationalCodeTextBox.Text = string.Empty;
            cardTextBox.Text = string.Empty;
            birthDateTimePicker.Value = DateTime.Now;
        }
    }
}
