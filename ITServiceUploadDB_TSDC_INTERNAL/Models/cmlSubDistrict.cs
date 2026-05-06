using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ITServiceUploadDB_TSDC_INTERNAL.Models
{
    public class cmlSubDistrict
    {
        [JsonPropertyName("subDistrictId")]
        public string tSubDistrictId { get; set; }

        [JsonPropertyName("districtId")]
        public string tDistrictId { get; set; }

        [JsonPropertyName("provinceId")]
        public string tProvinceId { get; set; }

        [JsonPropertyName("subDistrictName")]
        public string tSubDistrictName { get; set; }
        public string tSubDistrictNameEn { get; set; }
    }
}
