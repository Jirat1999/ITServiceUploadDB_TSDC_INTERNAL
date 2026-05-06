using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ITServiceUploadDB_TSDC_INTERNAL.Class;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ITServiceUploadDB_TSDC_INTERNAL
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> oLogger;
        private readonly C_PRCxILocationRepository oLocationRepository;
        private readonly C_PRCxILocationUpdateEnglishRepository oLocationUpdateEnglishRepository;
        private readonly C_PRCxIJsonReaderService oJsonReaderService;
        private readonly C_PRCxIExcelReaderService oExcelReaderService;

        public Worker(
            ILogger<Worker> oLogg,
            C_PRCxILocationRepository oLocationRepo,
            C_PRCxILocationUpdateEnglishRepository oLocationUpdateRepo,
            C_PRCxIJsonReaderService oJsonReader,
            C_PRCxIExcelReaderService oExcelReader)
        {
            oLogger = oLogg;
            oLocationRepository = oLocationRepo;
            oLocationUpdateEnglishRepository = oLocationUpdateRepo;
            oJsonReaderService = oJsonReader;
            oExcelReaderService = oExcelReader;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                oLogger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

                oLogger.LogInformation("Phase 1: Processing JSON File for Thai names...");
                var oJsonDataList = await oJsonReaderService.C_PRCoReadJsonFileAsync(stoppingToken);

                if (oJsonDataList != null && oJsonDataList.Any())
                {
                    await oLocationRepository.C_PRCxProcessAndInsertLocationDataAsync(oJsonDataList);
                }

                oLogger.LogInformation("Phase 2: Processing Excel File for English Names...");
                var oExcelDataList = await oExcelReaderService.C_PRCoReadExcelFileAsync(stoppingToken);

                if (oExcelDataList != null && oExcelDataList.Any())
                {
                    await oLocationUpdateEnglishRepository.C_PRCxProcessAndUpdateEnglishNamesAsync(oExcelDataList);
                }

                oLogger.LogInformation("ALL Data Migration Completed Successfully!");
            }
            catch (Exception oEx)
            {
                oLogger.LogError(oEx, "Worker encountered an unhandled exception.");
            }
            finally
            {
                Environment.Exit(0);
            }
        }
    }
}