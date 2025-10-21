using System.IO;
using System.Linq;
using System.Web.Mvc;
using CarRentalMvc.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;

namespace CarRentalMvc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private ApplicationDbContext db = ApplicationDbContext.Create();

        public ActionResult Index()
        {
            var rentals = db.Rentals.Include("Car").Include("User").ToList();
            return View(rentals);
        }

        public ActionResult DownloadPdf()
        {
            var rentals = db.Rentals.Include("Car").Include("User").ToList();
            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();
                doc.Add(new Paragraph("Laporan Penyewaan\n\n"));
                var table = new PdfPTable(6) { WidthPercentage = 100 };
                table.AddCell("ID"); table.AddCell("Car"); table.AddCell("User"); table.AddCell("Rent"); table.AddCell("Return"); table.AddCell("Total");
                foreach (var r in rentals)
                {
                    table.AddCell(r.Id.ToString());
                    table.AddCell(r.Car.MakeModel);
                    table.AddCell(r.User.UserName);
                    table.AddCell(r.RentDate.ToString("yyyy-MM-dd"));
                    table.AddCell(r.ReturnDate.ToString("yyyy-MM-dd"));
                    table.AddCell(r.TotalPrice.ToString("N2"));
                }
                doc.Add(table);
                doc.Close();
                return File(ms.ToArray(), "application/pdf", "Laporan_Penyewaan.pdf");
            }
        }

        public ActionResult DownloadExcel()
        {
            var rentals = db.Rentals.Include("Car").Include("User").ToList();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var p = new ExcelPackage())
            {
                var ws = p.Workbook.Worksheets.Add("Rentals");
                ws.Cells[1,1].Value = "ID"; ws.Cells[1,2].Value = "Car"; ws.Cells[1,3].Value = "User";
                ws.Cells[1,4].Value = "RentDate"; ws.Cells[1,5].Value = "ReturnDate"; ws.Cells[1,6].Value = "Total";
                int row = 2;
                foreach (var r in rentals)
                {
                    ws.Cells[row,1].Value = r.Id;
                    ws.Cells[row,2].Value = r.Car.MakeModel;
                    ws.Cells[row,3].Value = r.User.UserName;
                    ws.Cells[row,4].Value = r.RentDate.ToString("yyyy-MM-dd");
                    ws.Cells[row,5].Value = r.ReturnDate.ToString("yyyy-MM-dd");
                    ws.Cells[row,6].Value = r.TotalPrice;
                    row++;
                }
                var bytes = p.GetAsByteArray();
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Laporan_Penyewaan.xlsx");
            }
        }
    }
}
