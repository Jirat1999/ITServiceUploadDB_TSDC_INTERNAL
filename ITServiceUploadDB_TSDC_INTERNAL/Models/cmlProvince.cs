using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ITServiceUploadDB_TSDC_INTERNAL.Models
{
    public class cmlProvince
    {
        [JsonPropertyName("provinceId")]
        public string tProvinceId { get; set; }

        [JsonPropertyName("provinceName")]
        public string tProvinceName { get; set; }
        public string tProvinceNameEn { get; set; }
    }
}
