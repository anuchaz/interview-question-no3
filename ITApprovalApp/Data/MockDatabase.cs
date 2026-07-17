using ITApprovalApp.Models;

namespace ITApprovalApp.Data
{
    public static class MockDatabase
    {
        public static List<DocumentItem> GetDocuments()
        {
            var list = new List<DocumentItem>();
            for (int i = 1; i <= 10; i++)
            {
                list.Add(new DocumentItem
                {
                    Id = i,
                    Name = $"รายการที่ {i}",
                    Remark = "xxxxx",
                    Status = DocumentStatus.Pending
                });
            }
            return list;
        }
    }
}
