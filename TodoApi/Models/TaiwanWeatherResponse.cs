using System;
using System.Collections.Generic;

namespace TodoApi.Models
{
    public class WeatherResponse
    {
        public string Location { get; set; } = string.Empty;
        public string? WeatherDescription { get; set; }
        public string? TodayForecast { get; set; }
        public string? TomorrowForecast { get; set; }
    }

    public class TaiwanWeatherResponse
    {
        public CwaOpenData CwaOpenData { get; set; } = new();
    }

    public class CwaOpenData
    {
        public string Identifier { get; set; } = string.Empty;
        public string Sender { get; set; } = string.Empty;
        public DateTime Sent { get; set; }
        public string Status { get; set; } = string.Empty;
        public string MsgType { get; set; } = string.Empty;
        public string Scope { get; set; } = string.Empty;
        public string Dataid { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public Dataset Dataset { get; set; } = new();
    }

    public class Dataset
    {
        public DatasetInfo DatasetInfo { get; set; } = new();
        public Location Location { get; set; } = new();
        public ParameterSet ParameterSet { get; set; } = new();
    }

    public class DatasetInfo
    {
        public string DatasetDescription { get; set; } = string.Empty;
        public string DatasetLanguage { get; set; } = string.Empty;
        public DateTime IssueTime { get; set; }
    }

    public class Location
    {
        public string LocationName { get; set; } = string.Empty;
        public string StationId { get; set; } = string.Empty;
        public string Geocode { get; set; } = string.Empty;
    }

    public class ParameterSet
    {
        public string ParameterSetName { get; set; } = string.Empty;
        public List<Parameter> Parameter { get; set; } = new();
    }

    public class Parameter
    {
        public string? ParameterValue { get; set; }
    }
}