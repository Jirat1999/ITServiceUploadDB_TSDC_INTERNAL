using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExcelDataReader;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ITServiceUploadDB_TSDC_INTERNAL.Models;

namespace ITServiceUploadDB_TSDC_INTERNAL.Class
{
    public interface C_PRCxIExcelReaderService
    {
        Task<List<cmlLocationData>> C_PRCoReadExcelFileAsync(CancellationToken cancellationToken);
    }

    public class cExcelReaderService : C_PRCxIExcelReaderService
    {
        private readonly IConfiguration oConfigurat;
        private readonly ILogger<cExcelReaderService> oLogger;

        public cExcelReaderService(IConfiguration oConfiguration, ILogger<cExcelReaderService> oLogg)
        {
            oConfigurat = oConfiguration;
            oLogger = oLogg;
        }

        public async Task<List<cmlLocationData>> C_PRCoReadExcelFileAsync(CancellationToken oCancellationToken)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            string tFilePath = oConfigurat.GetValue<string>("FileSettings:ExcelFilePath");

            if (string.IsNullOrWhiteSpace(tFilePath)) throw new FileNotFoundException("Excel File path is not configured.");
            if (!File.Exists(tFilePath)) throw new FileNotFoundException($"Excel File not found: {tFilePath}");

            var oRawDataList = new List<cmlFlatExcelModel>();

            try
            {
                await Task.Run(() =>
                {
                    // ใช้ FileShare.ReadWrite เพื่อป้องกันไฟล์โดนล็อคจากโปรแกรมอื่น
                    using (var stream = File.Open(tFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            var result = reader.AsDataSet(new ExcelDataSetConfiguration() { ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true } });
                            var dataTable = result.Tables[0];

                            foreach (System.Data.DataRow row in dataTable.Rows)
                            {
                                oRawDataList.Add(new cmlFlatExcelModel
                                {
                                    tProvinceId = row["ProvinceID"]?.ToString()?.Replace(".0", ""),
                                    tProvinceNameEn = row["ProvinceEng"]?.ToString(),
                                    tDistrictId = row["DistrictID"]?.ToString()?.Replace(".0", ""),
                                    tDistrictNameEn = row["DistrictEngShort"]?.ToString(),
                                    tSubDistrictId = row["TambonID"]?.ToString()?.Replace(".0", ""),
                                    tSubDistrictNameEn = row["TambonEngShort"]?.ToString()
                                });
                            }
                        }
                    }
                }, oCancellationToken);
            }
            catch (IOException ex)
            {
                oLogger.LogError(ex, "File is locked or unavailable. Make sure the Excel file is not heavily restricted.");
                throw;
            }
            catch (Exception ex)
            {
                oLogger.LogError(ex, "Error reading or parsing the Excel file. Check if the structure matches the expectations.");
                throw;
            }

            return new List<cmlLocationData>
            {
                new cmlLocationData
                {
                    oProvinceList = oRawDataList
                        .Where(x => !string.IsNullOrEmpty(x.tProvinceId))
                        .Select(p => new cmlProvince { tProvinceId = p.tProvinceId, tProvinceNameEn = p.tProvinceNameEn })
                        .DistinctBy(p => p.tProvinceId).ToList(),

                    oDistrictList = oRawDataList
                        .Where(x => !string.IsNullOrEmpty(x.tDistrictId))
                        .Select(d => new cmlDistrict { tDistrictId = d.tDistrictId, tProvinceId = d.tProvinceId, tDistrictNameEn = d.tDistrictNameEn })
                        .DistinctBy(d => d.tDistrictId).ToList(),

                    oSubDistrictList = oRawDataList
                        .Where(x => !string.IsNullOrEmpty(x.tSubDistrictId))
                        .Select(s => new cmlSubDistrict { tSubDistrictId = s.tSubDistrictId, tDistrictId = s.tDistrictId, tProvinceId = s.tProvinceId, tSubDistrictNameEn = s.tSubDistrictNameEn })
                        .DistinctBy(s => s.tSubDistrictId).ToList()
                }
            };
        }
    }
}