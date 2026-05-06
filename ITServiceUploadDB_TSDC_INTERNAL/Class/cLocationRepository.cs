using Dapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITServiceUploadDB_TSDC_INTERNAL.Models;

namespace ITServiceUploadDB_TSDC_INTERNAL.Class
{
    public interface C_PRCxILocationRepository
    {
        Task C_PRCxProcessAndInsertLocationDataAsync(List<cmlLocationData> oDataList);
    }

    public class cLocationRepository : C_PRCxILocationRepository
    {
        private readonly ILogger<cLocationRepository> oLogger;
        private readonly C_PRCxIDbConnectionFactory oConnectionFactory;

        public cLocationRepository(C_PRCxIDbConnectionFactory oConnectionFac, ILogger<cLocationRepository> oLogg)
        {
            oConnectionFactory = oConnectionFac;
            oLogger = oLogg;
        }

        public async Task C_PRCxProcessAndInsertLocationDataAsync(List<cmlLocationData> oDataList)
        {
            var oDistinctProvince = oDataList.SelectMany(x => x.oProvinceList).GroupBy(p => p.tProvinceId).Select(g => g.First()).ToList();
            var oDistinctDistricts = oDataList.SelectMany(x => x.oDistrictList).GroupBy(d => d.tDistrictId).Select(g => g.First()).ToList();
            var oDistinctSubDistricts = oDataList.SelectMany(x => x.oSubDistrictList).GroupBy(s => s.tSubDistrictId).Select(g => g.First()).ToList();

            var oZipcodeMappings = oDataList.SelectMany(x => x.oSubDistrictList.Select(oSd => new
            {
                tZipCode = x.tZipCode,
                tSubDistrictId = oSd.tSubDistrictId
            }))
            .GroupBy(z => new { z.tZipCode, z.tSubDistrictId }).Select(g => g.First()).ToList();

            using (var oDb = oConnectionFactory.C_PRCoCreateConnection())
            {
                oDb.Open();
                using (var oTransaction = oDb.BeginTransaction())
                {
                    try
                    {
                        StringBuilder oSqlProvince = new StringBuilder();
                        oSqlProvince.AppendLine($"IF NOT EXISTS (SELECT 1 FROM {cmlTableNames.tProvince} WHERE FNProvince_id = @tProvinceId)");
                        oSqlProvince.AppendLine("BEGIN");
                        oSqlProvince.AppendLine($"INSERT INTO {cmlTableNames.tProvince} (FNProvince_id, FTProvince_name_th, FDCreatedate, FNIsActive) VALUES (@tProvinceId, @tProvinceName, GETDATE(), 1)");
                        oSqlProvince.AppendLine("END");
                        await oDb.ExecuteAsync(oSqlProvince.ToString(), oDistinctProvince, oTransaction);

                        StringBuilder oSqlDistrict = new StringBuilder();
                        oSqlDistrict.AppendLine($"IF NOT EXISTS (SELECT 1 FROM {cmlTableNames.tDistrict} WHERE FNDistrict_id = @tDistrictId AND FNProvince_id = @tProvinceId)");
                        oSqlDistrict.AppendLine("BEGIN");
                        oSqlDistrict.AppendLine($"INSERT INTO {cmlTableNames.tDistrict} (FNDistrict_id, FNProvince_id, FTDistrict_name_th, FDCreatedate, FNIsActive) VALUES (@tDistrictId, @tProvinceId, @tDistrictName, GETDATE(), 1)");
                        oSqlDistrict.AppendLine("END");
                        await oDb.ExecuteAsync(oSqlDistrict.ToString(), oDistinctDistricts, oTransaction);

                        StringBuilder oSqlSubDistrict = new StringBuilder();
                        oSqlSubDistrict.AppendLine($"IF NOT EXISTS (SELECT 1 FROM {cmlTableNames.tSubDistrict} WHERE FNSubdistrict_id = @tSubDistrictId AND FNDistrict_id = @tDistrictId AND FNProvince_id = @tProvinceId)");
                        oSqlSubDistrict.AppendLine("BEGIN");
                        oSqlSubDistrict.AppendLine($"INSERT INTO {cmlTableNames.tSubDistrict} (FNSubdistrict_id, FNDistrict_id, FNProvince_id, FTSubdistrict_name_th, FDCreatedDate, FNIsActive) VALUES (@tSubDistrictId, @tDistrictId, @tProvinceId, @tSubDistrictName, GETDATE(), 1)");
                        oSqlSubDistrict.AppendLine("END");
                        await oDb.ExecuteAsync(oSqlSubDistrict.ToString(), oDistinctSubDistricts, oTransaction);

                        StringBuilder oSqlZipCode = new StringBuilder();
                        oSqlZipCode.AppendLine($"IF NOT EXISTS (SELECT 1 FROM {cmlTableNames.tZipCode} WHERE FNSubdistrict_id = @tSubDistrictId AND FTZipcode = @tZipCode)");
                        oSqlZipCode.AppendLine("BEGIN");
                        oSqlZipCode.AppendLine($"INSERT INTO {cmlTableNames.tZipCode} (FNSubdistrict_id, FTZipcode, FDCreatedate, FNIsActive) VALUES (@tSubDistrictId, @tZipCode, GETDATE(), 1)");
                        oSqlZipCode.AppendLine("END");
                        await oDb.ExecuteAsync(oSqlZipCode.ToString(), oZipcodeMappings, oTransaction);

                        oTransaction.Commit();
                        oLogger.LogInformation("Phase 1: All Thai location data inserted successfully.");
                    }
                    catch (Exception ex)
                    {
                        oTransaction.Rollback();
                        oLogger.LogError(ex, "Insert transaction rolled back.");
                        throw;
                    }
                }
            }
        }
    }
}