using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Services
{
    public class ReportService
    {
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();

        public decimal GetTotalForPeriod(int userId, DateTime from, DateTime to)
        {
            var expenses = _expRepo.GetByUserAndDateRange(userId, from, to);
            return expenses.Sum(e => e.Amount);
        }

        public decimal GetTodayTotal(int userId)
        {
            return GetTotalForPeriod(userId, DateTime.Today, DateTime.Today);
        }

        public decimal GetWeekTotal(int userId)
        {
            var monday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            return GetTotalForPeriod(userId, monday, DateTime.Today);
        }

        public decimal GetMonthTotal(int userId, int month, int year)
        {
            var from = new DateTime(year, month, 1);
            var to = from.AddMonths(1).AddDays(-1);
            return GetTotalForPeriod(userId, from, to);
        }

        public Dictionary<string, decimal> GetCategoryBreakdown(int userId, int month, int year)
        {
            var expenses = _expRepo.GetByUserAndMonth(userId, month, year);
            return expenses
                .GroupBy(e => e.CategoryName)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }

        public decimal PredictNextMonth(int userId, int month, int year)
        {
            // Simple average-based prediction from past 3 months
            decimal total = 0;
            int count = 0;
            for (int i = 1; i <= 3; i++)
            {
                var dt = new DateTime(year, month, 1).AddMonths(-i);
                total += GetMonthTotal(userId, dt.Month, dt.Year);
                count++;
            }
            return count > 0 ? total / count : 0;
        }

        public void ExportToExcel(int userId, int month, int year, string filePath)
        {
            var expenses = _expRepo.GetByUserAndMonth(userId, month, year);
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Expenses");
                // Header
                ws.Cell(1, 1).Value = "Date";
                ws.Cell(1, 2).Value = "Category";
                ws.Cell(1, 3).Value = "Amount";
                ws.Cell(1, 4).Value = "Description";

                var headerRange = ws.Range(1, 1, 1, 4);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(108, 99, 255);
                headerRange.Style.Font.FontColor = XLColor.White;

                int row = 2;
                foreach (var e in expenses)
                {
                    ws.Cell(row, 1).Value = e.ExpenseDate.ToString("yyyy-MM-dd");
                    ws.Cell(row, 2).Value = e.CategoryName;
                    ws.Cell(row, 3).Value = e.Amount;
                    ws.Cell(row, 4).Value = e.Description;
                    row++;
                }

                // Summary
                ws.Cell(row + 1, 2).Value = "TOTAL";
                ws.Cell(row + 1, 3).FormulaA1 = $"=SUM(C2:C{row - 1})";
                ws.Cell(row + 1, 2).Style.Font.Bold = true;
                ws.Cell(row + 1, 3).Style.Font.Bold = true;

                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            }
        }
    }
}
