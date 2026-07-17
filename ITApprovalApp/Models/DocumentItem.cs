namespace ITApprovalApp.Models
{
    public enum DocumentStatus
    {
        Pending = 0,   
        Approved = 1,  
        Rejected = 2   
    }


    public class DocumentItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
        public string ApprovalNote { get; set; } = string.Empty;
        public DateTime? ActionDate { get; set; }

        /// ใช้เก็บสถานะการติ๊กเลือกบนหน้าจอ (ไม่ใช่ข้อมูลจริงในฐานข้อมูล)
        public bool IsChecked { get; set; }

        public string StatusText => Status switch
        {
            DocumentStatus.Pending => "รออนุมัติ",
            DocumentStatus.Approved => "อนุมัติ",
            DocumentStatus.Rejected => "ไม่อนุมัติ",
            _ => string.Empty
        };

        /// เลือกติ๊กเพื่อทำการอนุมัติ/ไม่อนุมัติได้เฉพาะรายการที่ยัง "รออนุมัติ" เท่านั้น
        public bool CanSelect => Status == DocumentStatus.Pending;
    }
}
