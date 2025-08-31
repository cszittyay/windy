module InsertData

open System
open System.Data
open FSharp.Data.Sql
open DbContext
open TiposWindy
open NormailizacionJSON

// ---------- Helpers ----------
let private toDate (d: DateOnly) = DateTime(d.Year, d.Month, d.Day)

// ---------- Inserción de Metadata ----------
let insertMetadata (sourceFile:string option) (p:WindyPayload) =
        let md = ctx.Dbo.WindyMetadata.Create()
        md.Name                <- p.metadata.name
        md.Latitude            <- p.metadata.latitude
        md.Longitude           <- p.metadata.longitude
        md.TimezoneAbbrev      <- p.metadata.timezone_abbrevation
        md.UtcTimeoffset       <- p.metadata.utc_timeoffset
        md.ModelrunUtc         <- DateTime.Parse(p.metadata.modelrun_utc, null, Globalization.DateTimeStyles.AssumeUniversal ||| Globalization.DateTimeStyles.AdjustToUniversal)
        md.ModelrunUpdateUtc   <- DateTime.Parse(p.metadata.modelrun_updatetime_utc, null, Globalization.DateTimeStyles.AssumeUniversal ||| Globalization.DateTimeStyles.AdjustToUniversal)
        md.GenerationTimeMs    <- p.metadata.generation_time_ms
        md.SourceFile          <- defaultArg sourceFile null
        // created_utc lo deja el DEFAULT
        ctx.SubmitUpdates()
         // 👇 después de SubmitUpdates, ya está poblado
        md.MetadataId

// ---------- Inserción por lotes: Hourly ----------
let insertHourlyBatch (metadataId:int) (rows: seq<HourlyRow>) =
    for r in rows do
        let row = ctx.Dbo.WindyHourly.Create()
        row.MetadataId          <- metadataId
        row.TsUtc               <- r.ts_utc
        row.Snowfraction        <- r.snowfraction
        row.WindspeedMs         <- r.windspeed_ms
        row.TemperatureC        <- r.temperature_c
        row.PrecipProbPct       <- (int16 r.precip_prob_pct)
        row.ConvectivePrecipMm  <- r.convective_precip_mm
        row.Pictocode           <- (int16 r.pictocode)
        row.FelttemperatureC    <- r.felttemperature_c
        row.PrecipitationMm     <- r.precipitation_mm
        row.Isdaylight          <- r.isdaylight
        row.Uvindex             <- (int16 r.uvindex)
        row.RelativehumidityPct <- (int16 r.relativehumidity_pct)
        row.SealevelpressureHpa <- r.sealevelpressure_hpa
        row.WinddirectionDeg    <- (int16 r.winddirection_deg)
        row.Rainspot            <- r.rainspot |> Option.toObj
    ctx.SubmitUpdates()

// ---------- Inserción por lotes: Daily ----------
let insertDailyBatch (metadataId:int) (rows: seq<DailyRow>) =
    for r in rows do
        let row = ctx.Dbo.WindyDaily.Create()
        row.MetadataId                 <- metadataId
        row.DayUtc                     <- toDate r.day_utc
        row.TemperatureInstantC        <- r.temperature_instant_c
        row.PrecipitationMm            <- r.precipitation_mm
        row.PredictabilityPct          <- (int16 r.predictability_pct)
        row.TemperatureMaxC            <- r.temperature_max_c
        row.SealevelpressureMeanHpa    <- r.sealevelpressure_mean_hpa
        row.WindspeedMeanMs            <- r.windspeed_mean_ms
        row.PrecipitationHours         <- r.precipitation_hours
        row.SealevelpressureMinHpa     <- r.sealevelpressure_min_hpa
        row.Pictocode                  <- (int16 r.pictocode)
        row.Snowfraction               <- r.snowfraction
        row.Humiditygreater90Hours     <- r.humiditygreater90_hours
        row.ConvectivePrecipitationMm  <- r.convective_precipitation_mm
        row.RelativehumidityMaxPct     <- (int16 r.relativehumidity_max_pct)
        row.TemperatureMinC            <- r.temperature_min_c
        row.WinddirectionDeg           <- (int16 r.winddirection_deg)
        row.FelttemperatureMaxC        <- r.felttemperature_max_c
        row.Indexto1hvaluesEnd         <- r.indexto1hvalues_end
        row.RelativehumidityMinPct     <- (int16 r.relativehumidity_min_pct)
        row.FelttemperatureMeanC       <- r.felttemperature_mean_c
        row.WindspeedMinMs             <- r.windspeed_min_ms
        row.FelttemperatureMinC        <- r.felttemperature_min_c
        row.PrecipProbabilityPct       <- (int16 r.precip_probability_pct)
        row.Uvindex                    <- (int16 r.uvindex)
        row.Indexto1hvaluesStart       <- r.indexto1hvalues_start
        row.Rainspot                   <- r.rainspot
        row.TemperatureMeanC           <- r.temperature_mean_c
        row.SealevelpressureMaxHpa     <- r.sealevelpressure_max_hpa
        row.RelativehumidityMeanPct    <- (int16 r.relativehumidity_mean_pct)
        row.PredictabilityClass        <- r.predictability_class
        row.WindspeedMaxMs             <- r.windspeed_max_ms
    ctx.SubmitUpdates()

