using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ITServiceUploadDB_TSDC_INTERNAL.Models;

namespace ITServiceUploadDB_TSDC_INTERNAL.Class
{
    public interface C_PRCxIDbConnectionFactory
    {
        IDbConnection C_PRCoCreateConnection();
    }

    public class cDbConnectionFactory : C_PRCxIDbConnectionFactory
    {
        private readonly IConfiguration oConfiguration;
        public cDbConnectionFactory(IConfiguration oConfig) => oConfiguration = oConfig;

        public IDbConnection C_PRCoCreateConnection()
        {
            var oConFig = oConfiguration.GetSection("ConnectionConfig").Get<cmlConnectionConfig>();

            if (oConFig == null)
            {
                throw new InvalidOperationException("Database configuration 'ConnectionConfig' is missing or invalid in appsettings.json.");
            }

            var oBuilder = new SqlConnectionStringBuilder
            {
                DataSource = oConFig.tServerDB,
                InitialCatalog = oConFig.tNameDB,
                IntegratedSecurity = oConFig.bIntegratedSecurity,
                Encrypt = oConFig.bEncrypt,
                TrustServerCertificate = oConFig.bTrustServerCertificate
            };

            if (!oConFig.bIntegratedSecurity)
            {
                oBuilder.UserID = oConFig.tUser;
                oBuilder.Password = oConFig.tPassword;
            }

            return new SqlConnection(oBuilder.ConnectionString);
        }
    }
}