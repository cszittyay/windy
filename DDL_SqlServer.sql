


CREATE TABLE dbo.Windy_Metadata (
  metadata_id       int IDENTITY(1,1) PRIMARY KEY,
  name              varchar(128)     NOT NULL,
  latitude          float            NOT NULL,
  longitude         float            NOT NULL,
  timezone_abbrev   varchar(16)     NOT NULL,
  utc_timeoffset    float            NOT NULL,
  modelrun_utc      datetime2(0)     NOT NULL,
  modelrun_update_utc datetime2(0)   NOT NULL,
  generation_time_ms float           NOT NULL,
  source_file       varchar(260)    NOT NULL,
  created_utc       datetime2(0)     NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Windy_Hourly (
  metadata_id            int           NOT NULL REFERENCES dbo.Windy_Metadata(metadata_id),
  ts_utc                 datetime2(0)  NOT NULL,
  snowfraction           float         NOT NULL,
  windspeed_ms           float         NOT NULL,
  temperature_c          float         NOT NULL,
  precip_prob_pct        smallint      NOT NULL,
  convective_precip_mm   float         NOT NULL,
  pictocode              smallint      NOT NULL,
  felttemperature_c      float         NOT NULL,
  precipitation_mm       float         NOT NULL,
  isdaylight             bit           NOT NULL,
  uvindex                smallint      NOT NULL,
  relativehumidity_pct   smallint      NOT NULL,
  sealevelpressure_hpa   float         NOT NULL,
  winddirection_deg      smallint      NOT NULL,
  rainspot               varchar(256) NOT NULL,
  CONSTRAINT PK_Windy_Hourly PRIMARY KEY (metadata_id, ts_utc)
);
CREATE INDEX IX_Windy_Hourly_Time ON dbo.Windy_Hourly(ts_utc);

CREATE TABLE dbo.Windy_Daily (
  metadata_id                int           NOT NULL REFERENCES dbo.Windy_Metadata(metadata_id),
  day_utc                    date          NOT NULL,
  temperature_instant_c      float         NOT NULL,
  precipitation_mm           float         NOT NULL,
  predictability_pct         smallint      NOT NULL,
  temperature_max_c          float         NOT NULL,
  sealevelpressure_mean_hpa  float         NOT NULL,
  windspeed_mean_ms          float         NOT NULL,
  precipitation_hours        float         NOT NULL,
  sealevelpressure_min_hpa   float         NOT NULL,
  pictocode                  smallint      NOT NULL,
  snowfraction               float         NOT NULL,
  humiditygreater90_hours    float         NOT NULL,
  convective_precipitation_mm float        NOT NULL,
  relativehumidity_max_pct   smallint      NOT NULL,
  temperature_min_c          float         NOT NULL,
  winddirection_deg          smallint      NOT NULL,
  felttemperature_max_c      float         NOT NULL,
  indexto1hvalues_end        int           NOT NULL,
  relativehumidity_min_pct   smallint      NOT NULL,
  felttemperature_mean_c     float         NOT NULL,
  windspeed_min_ms           float         NOT NULL,
  felttemperature_min_c      float         NOT NULL,
  precip_probability_pct     smallint      NOT NULL,
  uvindex                    smallint      NOT NULL,
  indexto1hvalues_start      int           NOT NULL,
  rainspot                   varchar(256) NOT NULL,
  temperature_mean_c         float         NOT NULL,
  sealevelpressure_max_hpa   float         NOT NULL,
  relativehumidity_mean_pct  smallint      NOT NULL,
  predictability_class       float         NOT NULL,
  windspeed_max_ms           float         NOT NULL,
  CONSTRAINT PK_Windy_Daily PRIMARY KEY (metadata_id, day_utc)
);


