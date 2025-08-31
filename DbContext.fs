module DbContext


open System
open FSharp.Data.Sql


[<Literal>]
let connectionString = "Server=LAPTOP-9EH9CLGC\MSSQLSERVER03;Database=Windy;Trusted_Connection=True;TrustServerCertificate=True;"

[<Literal>]
let useOptionTypes = FSharp.Data.Sql.Common.NullableColumnType.OPTION

type sqlWindy = SqlDataProvider<Common.DatabaseProviderTypes.MSSQLSERVER, connectionString, UseOptionTypes = useOptionTypes>

let ctx = sqlWindy.GetDataContext()


