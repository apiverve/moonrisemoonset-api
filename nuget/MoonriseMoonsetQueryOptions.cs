using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MoonriseMoonset
{
    /// <summary>
    /// Query options for the Moonrise Moonset API
    /// </summary>
    public class MoonriseMoonsetQueryOptions
    {
        /// <summary>
        /// The latitude of the location
        /// </summary>
        [JsonProperty("lat")]
        public double Lat { get; set; }

        /// <summary>
        /// The longitude of the location
        /// </summary>
        [JsonProperty("lon")]
        public double Lon { get; set; }

        /// <summary>
        /// The date to get the moonrise and moonset times for (MM-dd-yyyy)
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// Also return the IANA timezone of the coordinates and moonrise/moonset as local ISO 8601 times
        /// </summary>
        [JsonProperty("local")]
        public bool? Local { get; set; }
    }
}
