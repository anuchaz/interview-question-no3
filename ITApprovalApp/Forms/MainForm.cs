using ITApprovalApp.Data;
using ITApprovalApp.Models;

namespace ITApprovalApp.Forms
{
    /// <summary>
    /// </summary>
    public class MainForm : Form
    {
        private readonly List<DocumentItem> _items;
        private DataGridView _grid = null!;

        public MainForm()
        {
            _items = MockDatabase.GetDocuments();

            Text = "IT 03-1";
            ClientSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Tahoma", 9F);
            BackColor = Color.White;

            BuildUi();
            RefreshGrid();
        }

        private void BuildUi()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(39, 174, 96)
            };
            var lblTitle = new Label
            {
                Text = "IT 03-1",
                ForeColor = Color.White,
                Font = new Font("Tahoma", 11F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            header.Controls.Add(lblTitle);

            var toolPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(10, 6, 10, 6)
            };

            var btnApprove = new Button
            {
                Text = "อนุมัติ",
                Size = new Size(100, 32),
                Location = new Point(10, 6),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += BtnApprove_Click;

            var btnReject = new Button
            {
                Text = "ไม่อนุมัติ",
                Size = new Size(100, 32),
                Location = new Point(120, 6),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += BtnReject_Click;

            toolPanel.Controls.Add(btnApprove);
            toolPanel.Controls.Add(btnReject);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EditMode = DataGridViewEditMode.EditOnEnter
            };
            _grid.CellContentClick += Grid_CellContentClick;
            _grid.CellFormatting += Grid_CellFormatting;

            var colCheck = new DataGridViewCheckBoxColumn
            {
                Name = "colCheck",
                HeaderText = "",
                Width = 40,
                FillWeight = 10
            };
            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "รายการ",
                ReadOnly = true,
                FillWeight = 35
            };
            var colRemark = new DataGridViewTextBoxColumn
            {
                Name = "colRemark",
                HeaderText = "หมายเหตุ",
                ReadOnly = true,
                FillWeight = 25
            };
            var colStatus = new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "สถานะเอกสาร",
                ReadOnly = true,
                FillWeight = 20
            };

            _grid.Columns.AddRange(colCheck, colName, colRemark, colStatus);

            Controls.Add(_grid);
            Controls.Add(toolPanel);
            Controls.Add(header);
        }

        private void RefreshGrid()
        {
            _grid.Rows.Clear();
            foreach (var item in _items)
            {
                int idx = _grid.Rows.Add(item.IsChecked, item.Name, item.Remark, item.StatusText);
                var row = _grid.Rows[idx];
                row.Tag = item;

                row.Cells["colCheck"].ReadOnly = !item.CanSelect;
                row.Cells["colCheck"].Style.BackColor = item.CanSelect ? Color.White : Color.Gainsboro;
                if (!item.CanSelect)
                {
                    row.Cells["colCheck"].Value = false;
                    item.IsChecked = false;
                }
            }
        }

        private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_grid.Columns[e.ColumnIndex].Name != "colStatus") return;
            if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].Tag is not DocumentItem item) return;

            e.CellStyle!.ForeColor = item.Status switch
            {
                DocumentStatus.Approved => Color.FromArgb(39, 174, 96),
                DocumentStatus.Rejected => Color.FromArgb(231, 76, 60),
                _ => Color.FromArgb(230, 126, 34)
            };
            e.CellStyle.Font = new Font(_grid.Font, FontStyle.Bold);
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_grid.Columns[e.ColumnIndex].Name != "colCheck") return;
            if (_grid.Rows[e.RowIndex].Tag is not DocumentItem item) return;
            if (!item.CanSelect) return;

            _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            bool val = (bool)(_grid.Rows[e.RowIndex].Cells["colCheck"].Value ?? false);
            item.IsChecked = val;
        }

        private List<DocumentItem> GetCheckedPendingItems()
        {
            return _items.Where(i => i.IsChecked && i.CanSelect).ToList();
        }

        private void BtnApprove_Click(object? sender, EventArgs e)
        {
            _grid.EndEdit();
            var selected = GetCheckedPendingItems();
            if (selected.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการอนุมัติ (เฉพาะรายการที่รออนุมัติ)",
                    "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var modal = new ApproveModal(selected.Count);
            var result = modal.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                foreach (var item in selected)
                {
                    item.Status = DocumentStatus.Approved;
                    item.ApprovalNote = modal.RemarkText;
                    item.ActionDate = DateTime.Now;
                    item.IsChecked = false;
                }
                RefreshGrid();
            }
        }

        private void BtnReject_Click(object? sender, EventArgs e)
        {
            _grid.EndEdit();
            var selected = GetCheckedPendingItems();
            if (selected.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการไม่อนุมัติ (เฉพาะรายการที่รออนุมัติ)",
                    "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var modal = new RejectModal(selected.Count);
            var result = modal.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                foreach (var item in selected)
                {
                    item.Status = DocumentStatus.Rejected;
                    item.ApprovalNote = modal.RemarkText;
                    item.ActionDate = DateTime.Now;
                    item.IsChecked = false;
                }
                RefreshGrid();
            }
        }
    }
}
