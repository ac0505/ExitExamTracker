using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ClosedXML.Excel;

namespace ExitExamTracker
{
    public sealed class StudentRecord
    {
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string StudentID { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string Attempt1 { get; set; } = "-/100";
        public string Attempt2 { get; set; } = "-/100";
        public string Attempt3 { get; set; } = "-/100";
        public string Overall { get; set; } = "C";
        public string Term { get; set; } = string.Empty;
        public string SchoolYear { get; set; } = string.Empty;
    }

    internal static class StudentImportHelper
    {
        public static List<StudentRecord> ReadRecordsFromFile(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();

            List<List<string>> rawRows = ext switch
            {
                ".xlsx" => ReadXlsx(filePath),
                ".csv" => ReadCsv(filePath),
                _ => throw new NotSupportedException("Unsupported file type. Please upload a .csv or .xlsx file.")
            };

            return ParseRows(rawRows);
        }

        public static List<StudentRecord> ParseRows(List<List<string>> rawRows)
        {
            var records = new List<StudentRecord>();
            if (rawRows.Count == 0) return records;

            List<string> headers = rawRows[0];
            var colIndexToTarget = new Dictionary<int, string>();

            for (int i = 0; i < headers.Count; i++)
            {
                string? target = MatchColumnName(headers[i]);
                if (target != null && !colIndexToTarget.ContainsValue(target))
                {
                    colIndexToTarget[i] = target;
                }
            }

            int startRowIndex = 1;
            if (colIndexToTarget.Count < 2)
            {
                colIndexToTarget.Clear();
                string[] standardOrder =
                {
                    "LastName", "FirstName", "Username", "StudentID", "CourseCode",
                    "Attempt1", "Attempt2", "Attempt3", "Overall"
                };

                for (int i = 0; i < Math.Min(headers.Count, standardOrder.Length); i++)
                {
                    colIndexToTarget[i] = standardOrder[i];
                }
                startRowIndex = 0;
            }

            for (int r = startRowIndex; r < rawRows.Count; r++)
            {
                List<string> rowValues = rawRows[r];
                if (rowValues.All(string.IsNullOrWhiteSpace)) continue;

                var record = new StudentRecord();

                for (int c = 0; c < rowValues.Count; c++)
                {
                    if (!colIndexToTarget.TryGetValue(c, out string? target)) continue;
                    string val = rowValues[c].Trim();

                    switch (target)
                    {
                        case "LastName": record.LastName = val; break;
                        case "FirstName": record.FirstName = val; break;
                        case "Username": record.Username = val; break;
                        case "StudentID": record.StudentID = val; break;
                        case "CourseCode": record.CourseCode = val; break;
                        case "Attempt1": record.Attempt1 = FormatScore(val); break;
                        case "Attempt2": record.Attempt2 = FormatScore(val); break;
                        case "Attempt3": record.Attempt3 = FormatScore(val); break;
                        case "Term": record.Term = DgvStyle.FormatTerm(val); break;
                        case "SchoolYear": record.SchoolYear = DgvStyle.FormatSchoolYear(val); break;
                    }
                }

                // Only P if any of the 3 attempts is 70 and above, otherwise C
                record.Overall = DgvStyle.CalculateOverallStatus(record.Attempt1, record.Attempt2, record.Attempt3);
                records.Add(record);
            }

            return records;
        }

        public static string? MatchColumnName(string header)
        {
            if (string.IsNullOrWhiteSpace(header)) return null;

            string clean = new string(header.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

            if (clean == "term" || clean == "semester" || clean == "sem" || clean.Contains("term"))
                return "Term";

            if (clean.Contains("schoolyear") || clean.Contains("academicyear") || clean == "sy" || clean == "ay" || clean == "year" ||
                (clean.Contains("school") && clean.Contains("year")) || (clean.Contains("academic") && clean.Contains("year")))
                return "SchoolYear";

            if (clean.Contains("attempt1") || clean.Contains("att1") || clean.Contains("exam1") || clean.Contains("score1") || clean.Contains("1stattempt") || clean == "attempt01")
                return "Attempt1";

            if (clean.Contains("attempt2") || clean.Contains("att2") || clean.Contains("exam2") || clean.Contains("score2") || clean.Contains("2ndattempt") || clean == "attempt02")
                return "Attempt2";

            if (clean.Contains("attempt3") || clean.Contains("att3") || clean.Contains("exam3") || clean.Contains("score3") || clean.Contains("3rdattempt") || clean == "attempt03")
                return "Attempt3";

            if (clean == "lastname" || clean == "surname" || clean == "familyname" || clean == "lname" || clean.Contains("lastname"))
                return "LastName";

            if (clean == "firstname" || clean == "givenname" || clean == "fname" || clean.Contains("firstname"))
                return "FirstName";

            if (clean == "username" || clean == "user" || clean == "account" || clean == "uname" || clean.Contains("username"))
                return "Username";

            if (clean.Contains("studentid") || clean.Contains("studentno") || clean.Contains("studentnum") || clean.Contains("studentnumber") ||
                clean.Contains("idnumber") || clean.Contains("idno") || clean == "id" || (clean.Contains("student") && clean.Contains("id")))
                return "StudentID";

            if (clean.Contains("course") || clean.Contains("subject") || clean == "code" || clean == "class")
                return "CourseCode";

            if (clean.Contains("overall") || clean.Contains("status") || clean.Contains("remark") || clean.Contains("result") || clean == "grade")
                return "Overall";

            return null;
        }

        public static string FormatScore(string val)
        {
            if (string.IsNullOrWhiteSpace(val) || val == "-") return "-/100";
            if (val.Contains('/')) return val;
            if (double.TryParse(val, out _)) return $"{val}/100";
            return val;
        }

        public static List<List<string>> ReadXlsx(string filePath)
        {
            var rows = new List<List<string>>();
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheets.FirstOrDefault();
            if (worksheet == null) return rows;

            var range = worksheet.RangeUsed();
            if (range == null) return rows;

            int firstRow = range.FirstRow().RowNumber();
            int lastRow = range.LastRow().RowNumber();
            int firstCol = range.FirstColumn().ColumnNumber();
            int lastCol = range.LastColumn().ColumnNumber();

            for (int r = firstRow; r <= lastRow; r++)
            {
                var rowList = new List<string>();
                bool hasValue = false;
                for (int c = firstCol; c <= lastCol; c++)
                {
                    var cell = worksheet.Cell(r, c);
                    string val = cell.GetFormattedString();
                    if (string.IsNullOrWhiteSpace(val))
                    {
                        val = cell.Value.ToString();
                    }
                    val = val?.Trim() ?? string.Empty;
                    if (!string.IsNullOrEmpty(val)) hasValue = true;
                    rowList.Add(val);
                }
                if (hasValue)
                {
                    rows.Add(rowList);
                }
            }

            return rows;
        }

        public static List<List<string>> ReadCsv(string filePath)
        {
            var result = new List<List<string>>();
            char delimiter = DetectCsvDelimiter(filePath);

            using var reader = new StreamReader(filePath, Encoding.UTF8);
            var currentLine = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            int c;
            while ((c = reader.Read()) != -1)
            {
                char ch = (char)c;

                if (ch == '"')
                {
                    if (inQuotes && reader.Peek() == '"')
                    {
                        reader.Read();
                        currentField.Append('"');
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == delimiter && !inQuotes)
                {
                    currentLine.Add(currentField.ToString().Trim());
                    currentField.Clear();
                }
                else if ((ch == '\r' || ch == '\n') && !inQuotes)
                {
                    if (ch == '\r' && reader.Peek() == '\n')
                    {
                        reader.Read();
                    }

                    currentLine.Add(currentField.ToString().Trim());
                    currentField.Clear();

                    if (currentLine.Any(s => !string.IsNullOrWhiteSpace(s)))
                    {
                        result.Add(currentLine);
                    }
                    currentLine = new List<string>();
                }
                else
                {
                    currentField.Append(ch);
                }
            }

            if (currentField.Length > 0 || currentLine.Count > 0)
            {
                currentLine.Add(currentField.ToString().Trim());
                if (currentLine.Any(s => !string.IsNullOrWhiteSpace(s)))
                {
                    result.Add(currentLine);
                }
            }

            return result;
        }

        private static char DetectCsvDelimiter(string filePath)
        {
            try
            {
                using var r = new StreamReader(filePath, Encoding.UTF8);
                string? line = r.ReadLine();
                if (line != null)
                {
                    int semicolons = line.Count(ch => ch == ';');
                    int commas = line.Count(ch => ch == ',');
                    if (semicolons > commas) return ';';
                }
            }
            catch { }
            return ',';
        }
    }
}
