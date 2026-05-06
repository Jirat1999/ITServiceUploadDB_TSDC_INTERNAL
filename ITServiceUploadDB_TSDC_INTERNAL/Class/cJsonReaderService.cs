using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ITServiceUploadDB_TSDC_INTERNAL.Models;

namespace ITServiceUploadDB_TSDC_INTERNAL.Class
{
    public interface C_PRCxIJsonReaderService
    {
        Task<List<cmlLocationData>> C_PRCoReadJsonFileAsync(CancellationToken cancellationToken);
    }

    public class cJsonReaderService : C_PRCxIJsonReaderService
    {
        private readonly IConfiguration oConfigurat;
        private readonly ILogger<cJsonReaderService> oLogger;

        public cJsonReaderService(IConfiguration oConfiguration, ILogger<cJsonReaderService> oLogg)
        {
            oConfigurat = oConfiguration;
            oLogger = oLogg;
        }

        public async Task<List<cmlLocationData>> C_PRCoReadJsonFileAsync(CancellationToken oCancellationToken)
        {
            try
            {
                string tFilePath = oConfigurat.GetValue<string>("FileSettings:JsonFilePath");
                if (string.IsNullOrWhiteSpace(tFilePath)) throw new FileNotFoundException("JSON File path is not configured.");
                if (!File.Exists(tFilePath)) throw new FileNotFoundException($"JSON File not found: {tFilePath}");

                string jsonString = await File.ReadAllTextAsync(tFilePath, oCancellationToken);
                return JsonSerializer.Deserialize<List<cmlLocationData>>(jsonString);
            }
            catch (JsonException ex)
            {
                oLogger.LogError(ex, "Failed to deserialize JSON. The file format might be invalid.");
                throw;
            }
            catch (Exception ex)
            {
                oLogger.LogError(ex, "An unexpected error occurred while reading the JSON file.");
                throw;
            }
        }
    }
}