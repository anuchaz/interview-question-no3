namespace ITApprovalApp.Forms
{
    /// <summary>
    /// </summary>
    public class ApproveModal : Form
    {
        private readonly TextBox _txtRemark;
        public string RemarkText => _txtRemark.Text.Trim();

        public ApproveModal(int selectedCount)
        {
            Text = "IT 03-2";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 300);
            Font = new Font("Tahoma", 9F);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(41, 128, 185)
            };
            var lblHeader = new Label
            {
                Text = "ยืนยันการอนุมัติ",
                ForeColor = Color.White,
                Font = new Font("Tahoma", 11F, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            header.Controls.Add(lblHeader);

            var lblInfo = new Label
            {
                Text = $"รายการที่เลือก : {selectedCount} รายการ",
                AutoSize = true,
                Location = new Point(16, 52),
                ForeColor = Color.DimGray
            };

            var lblRemark = new Label
            {
                Text = "หมายเหตุ :",
                AutoSize = true,
                Location = new Point(16, 82)
            };

            _txtRemark = new TextBox
            {
                Multiline = true,
                Location = new Point(16, 106),
                Size = new Size(448, 120),
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle
            };

            var btnApprove = new Button
            {
                Text = "อนุมัติ",
                Size = new Size(100, 34),
                Location = new Point(280, 240),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            var btnCancel = new Button
            {
                Text = "ยกเลิก",
                Size = new Size(100, 34),
                Location = new Point(388, 240),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(_txtRemark);
            Controls.Add(lblRemark);
            Controls.Add(lblInfo);
            Controls.Add(btnApprove);
            Controls.Add(btnCancel);
            Controls.Add(header);

            AcceptButton = btnApprove;
            CancelButton = btnCancel;
        }
    }
}
