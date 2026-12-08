namespace TextAnalyzer

open System
open System.IO

module TextFileInput =
    let loadTextFile (path: string) =
        try
            Ok (File.ReadAllText path)
        with
        | :? IOException as error -> Error error.Message
        | :? UnauthorizedAccessException as error -> Error error.Message
