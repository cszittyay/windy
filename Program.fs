open System
open TiposWindy
open NormailizacionJSON
open DbContext
open InsertData

[<EntryPoint>]
let main argv =
  if argv.Length < 1 then
    eprintfn "Uso: WindyIngest <archivo.json> [chunkHourly=2000] [chunkDaily=1000]"
    1
  else
    let jsonPath = argv[0]
    let chunkH = if argv.Length > 1 then int argv[1] else 2000
    let chunkD = if argv.Length > 2 then int argv[2] else 1000

    printfn "Cargando JSON: %s" jsonPath
    let payload = loadPayload jsonPath

    printfn "Insertando metadata..."
    let metaId = insertMetadata (Some (IO.Path.GetFileName jsonPath)) payload
    
    printfn "Normalizando horario..."
    let hourly = toHourlyRows payload
    printfn "Insertando horario ..."
    insertHourlyBatch metaId hourly 

    printfn "Normalizando diario..."
    let daily = toDailyRows payload
    printfn "Insertando diario ..."
    insertDailyBatch metaId daily

    printfn "OK."
    0
