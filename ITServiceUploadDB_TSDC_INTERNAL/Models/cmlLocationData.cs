using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ITServiceUploadDB_TSDC_INTERNAL.Models
{
    public class cmlLocationData
    {
        [JsonPropertyName("zipCode")]
        public string tZipCode { get; set; }

        [JsonPropertyName("subDistrictList")]
        public List<cmlSubDistrict> oSubDistrictList { get; set; }

        [JsonPropertyName("districtList")]
        public List<cmlDistrict> oDistrictList { get; set; }

        [JsonPropertyName("provinceList")]
        public List<cmlProvince> oProvinceList { get; set; }
    }
}
