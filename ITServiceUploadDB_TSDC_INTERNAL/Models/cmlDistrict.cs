using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ITServiceUploadDB_TSDC_INTERNAL.Models
{
    public class cmlDistrict
    {
        [JsonPropertyName("districtId")]
        public string tDistrictId { get; set; }

        [JsonPropertyName("districtName")]
        public string tDistrictName { get; set; }

        [JsonPropertyName("provinceId")]
        public string tProvinceId { get; set; }
        public string tDistrictNameEn { get; set; }
    }
}
