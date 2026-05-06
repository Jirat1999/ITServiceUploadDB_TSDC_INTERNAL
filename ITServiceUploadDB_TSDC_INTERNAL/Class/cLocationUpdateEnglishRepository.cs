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
    public interface C_PRCxILocationUpdateEnglishRepository
    {
        Task C_PRCxProcessAndUpdateEnglishNamesAsync(List<cmlLocationData> oDataList);
    }

    public class cLocationUpdateEnglishRepository : C_PRCxILocationUpdateEnglishRepository
    {
        private readonly ILogger<cLocationUpdateEnglishRepository> oLogger;
        private readonly C_PRCxIDbConnectionFactory oConnectionFactory;

        public cLocationUpdateEnglishRepository(C_PRCxIDbConnectionFactory oConnectionFac, ILogger<cLocationUpdateEnglishRepository> oLogg)
        {
            oConnectionFactory = oConnectionFac;
            oLogger = oLogg;
        }

        public async Task C_PRCxProcessAndUpdateEnglishNamesAsync(List<cmlLocationData> oDataList)
        {
            var oDistinctProvince = oDataList.SelectMany(x => x.oProvinceList).Where(p => !string.IsNullOrEmpty(p.tProvinceNameEn)).GroupBy(p => p.tProvinceId).Select(g => g.First()).ToList();
            var oDistinctDistricts = oDataList.SelectMany(x => x.oDistrictList).Where(d => !string.IsNullOrEmpty(d.tDistrictNameEn)).GroupBy(d => d.tDistrictId).Select(g => g.First()).ToList();
            var oDistinctSubDistricts = oDataList.SelectMany(x => x.oSubDistrictList).Where(s => !string.IsNullOrEmpty(s.tSubDistrictNameEn)).GroupBy(s => s.tSubDistrictId).Select(g => g.First()).ToList();

            using (var oDb = oConnectionFactory.C_PRCoCreateConnection())
            {
                oDb.Open();
                using (var oTransaction = oDb.BeginTransaction())
                {
                    try
                    {
                        StringBuilder oSqlProvince = new StringBuilder();
                        oSqlProvince.AppendLine($"UPDATE {cmlTableNames.tProvince} SET FTProvince_name_en = @tProvinceNameEn WHERE FNProvince_id = @tProvinceId");
                        await oDb.ExecuteAsync(oSqlProvince.ToString(), oDistinctProvince, oTransaction);

                        StringBuilder oSqlDistrict = new StringBuilder();
                        oSqlDistrict.AppendLine($"UPDATE {cmlTableNames.tDistrict} SET FTDistrict_name_en = @tDistrictNameEn WHERE FNDistrict_id = @tDistrictId AND FNProvince_id = @tProvinceId");
                        await oDb.ExecuteAsync(oSqlDistrict.ToString(), oDistinctDistricts, oTransaction);

                        StringBuilder oSqlSubDistrict = new StringBuilder();
                        oSqlSubDistrict.AppendLine($"UPDATE {cmlTableNames.tSubDistrict} SET FTSubdistrict_name_en = @tSubDistrictNameEn WHERE FNSubdistrict_id = @tSubDistrictId AND FNDistrict_id = @tDistrictId AND FNProvince_id = @tProvinceId");
                        await oDb.ExecuteAsync(oSqlSubDistrict.ToString(), oDistinctSubDistricts, oTransaction);

                        oTransaction.Commit();
                        oLogger.LogInformation("Phase 2: All English names updated successfully.");
                    }
                    catch (Exception ex)
                    {
                        oTransaction.Rollback();
                        oLogger.LogError(ex, "Update transaction rolled back.");
                        throw;
                    }
                }
            }
        }
    }
}