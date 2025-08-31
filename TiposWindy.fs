module TiposWindy

// ttps://my.meteoblue.com/packages/basic-1h_basic-day?apikey=vspdA7W9e8xoSV23&lat=-33.0302&lon=-60.6404&asl=28&format=json

open System
open System.Text.Json
open System.Text.Json.Serialization

[<CLIMutable>]
type Metadata = {
  name: string
  height: float
  timezone_abbrevation: string
  latitude: float
  modelrun_utc: string
  longitude: float
  utc_timeoffset: float
  generation_time_ms: float
  modelrun_updatetime_utc: string
}

[<CLIMutable>]
type Units = {
  predictability: string
  precipitation: string
  windspeed: string
  precipitation_probability: string
  relativehumidity: string
  temperature: string
  time: string
  pressure: string
  winddirection: string
}

[<CLIMutable>]
type Data1h = {
  time: string[]
  snowfraction: float[]
  windspeed: float[]
  temperature: float[]
  precipitation_probability: int[]
  convective_precipitation: float[]
  rainspot: string[]          // matriz codificada como cadenas
  pictocode: int[]
  felttemperature: float[]
  precipitation: float[]
  isdaylight: int[]
  uvindex: int[]
  relativehumidity: int[]
  sealevelpressure: float[]
  winddirection: int[]
}

[<CLIMutable>]
type DataDay = {
  time: string[]
  temperature_instant: float[]
  precipitation: float[]
  predictability: int[]
  temperature_max: float[]
  sealevelpressure_mean: float[]
  windspeed_mean: float[]
  precipitation_hours: float[]
  sealevelpressure_min: float[]
  pictocode: int[]
  snowfraction: float[]
  humiditygreater90_hours: float[]
  convective_precipitation: float[]
  relativehumidity_max: int[]
  temperature_min: float[]
  winddirection: int[]
  felttemperature_max: float[]
  indexto1hvalues_end: int[]
  relativehumidity_min: int[]
  felttemperature_mean: float[]
  windspeed_min: float[]
  felttemperature_min: float[]
  precipitation_probability: int[]
  uvindex: int[]
  indexto1hvalues_start: int[]
  rainspot: string[]
  temperature_mean: float[]
  sealevelpressure_max: float[]
  relativehumidity_mean: int[]
  predictability_class: float[]
  windspeed_max: float[]
}

[<CLIMutable>]
type WindyPayload = {
  metadata: Metadata
  units: Units
  data_1h: Data1h
  data_day: DataDay
}

let private jsonOptions =
  let o = JsonSerializerOptions(PropertyNameCaseInsensitive = true)
  o

let loadPayload (jsonPath:string) =
  JsonSerializer.Deserialize<WindyPayload>(System.IO.File.ReadAllText jsonPath, jsonOptions)



