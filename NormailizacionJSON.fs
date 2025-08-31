module NormailizacionJSON

open System
open TiposWindy


[<CLIMutable>]
type HourlyRow = {
  ts_utc: DateTime              // "YYYY-MM-DD hh:mm"
  snowfraction: float
  windspeed_ms: float
  temperature_c: float
  precip_prob_pct: int
  convective_precip_mm: float
  pictocode: int
  felttemperature_c: float
  precipitation_mm: float
  isdaylight: bool
  uvindex: int
  relativehumidity_pct: int
  sealevelpressure_hpa: float
  winddirection_deg: int
  // opcionalmente guardamos el “rainspot” textual:
  rainspot: string option
}

[<CLIMutable>]
type DailyRow = {
  day_utc: DateOnly
  temperature_instant_c: float
  precipitation_mm: float
  predictability_pct: int
  temperature_max_c: float
  sealevelpressure_mean_hpa: float
  windspeed_mean_ms: float
  precipitation_hours: float
  sealevelpressure_min_hpa: float
  pictocode: int
  snowfraction: float
  humiditygreater90_hours: float
  convective_precipitation_mm: float
  relativehumidity_max_pct: int
  temperature_min_c: float
  winddirection_deg: int
  felttemperature_max_c: float
  indexto1hvalues_end: int
  relativehumidity_min_pct: int
  felttemperature_mean_c: float
  windspeed_min_ms: float
  felttemperature_min_c: float
  precip_probability_pct: int
  uvindex: int
  indexto1hvalues_start: int
  rainspot: string
  temperature_mean_c: float
  sealevelpressure_max_hpa: float
  relativehumidity_mean_pct: int
  predictability_class: float
  windspeed_max_ms: float
}

let toHourlyRows (p:WindyPayload) =
  let h = p.data_1h
  let n = h.time.Length
  // rainspot puede no coincidir en longitud con otras series si Windy cambia el set;
  // usamos acceso seguro por índice
  let safeRainspot i =
    if h.rainspot <> null && i < h.rainspot.Length then Some h.rainspot[i] else None
  seq {
    for i in 0 .. n-1 do
      yield {
        ts_utc = DateTime.Parse(h.time[i])                  // UTC
        snowfraction = h.snowfraction[i]
        windspeed_ms = h.windspeed[i]
        temperature_c = h.temperature[i]
        precip_prob_pct = h.precipitation_probability[i]
        convective_precip_mm = h.convective_precipitation[i]
        pictocode = h.pictocode[i]
        felttemperature_c = h.felttemperature[i]
        precipitation_mm = h.precipitation[i]
        isdaylight = (h.isdaylight[i] = 1)
        uvindex = h.uvindex[i]
        relativehumidity_pct = h.relativehumidity[i]
        sealevelpressure_hpa = h.sealevelpressure[i]
        winddirection_deg = h.winddirection[i]
        rainspot = safeRainspot i
      }
  }

let toDailyRows (p:WindyPayload) =
  let d = p.data_day
  let n = d.time.Length
  seq {
    for i in 0 .. n-1 do
      yield {
        day_utc = DateOnly.Parse(d.time[i])
        temperature_instant_c = d.temperature_instant[i]
        precipitation_mm = d.precipitation[i]
        predictability_pct = d.predictability[i]
        temperature_max_c = d.temperature_max[i]
        sealevelpressure_mean_hpa = d.sealevelpressure_mean[i]
        windspeed_mean_ms = d.windspeed_mean[i]
        precipitation_hours = d.precipitation_hours[i]
        sealevelpressure_min_hpa = d.sealevelpressure_min[i]
        pictocode = d.pictocode[i]
        snowfraction = d.snowfraction[i]
        humiditygreater90_hours = d.humiditygreater90_hours[i]
        convective_precipitation_mm = d.convective_precipitation[i]
        relativehumidity_max_pct = d.relativehumidity_max[i]
        temperature_min_c = d.temperature_min[i]
        winddirection_deg = d.winddirection[i]
        felttemperature_max_c = d.felttemperature_max[i]
        indexto1hvalues_end = d.indexto1hvalues_end[i]
        relativehumidity_min_pct = d.relativehumidity_min[i]
        felttemperature_mean_c = d.felttemperature_mean[i]
        windspeed_min_ms = d.windspeed_min[i]
        felttemperature_min_c = d.felttemperature_min[i]
        precip_probability_pct = d.precipitation_probability[i]
        uvindex = d.uvindex[i]
        indexto1hvalues_start = d.indexto1hvalues_start[i]
        rainspot = d.rainspot[i]
        temperature_mean_c = d.temperature_mean[i]
        sealevelpressure_max_hpa = d.sealevelpressure_max[i]
        relativehumidity_mean_pct = d.relativehumidity_mean[i]
        predictability_class = d.predictability_class[i]
        windspeed_max_ms = d.windspeed_max[i]
      }
  }


