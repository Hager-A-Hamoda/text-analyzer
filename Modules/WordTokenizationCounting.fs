namespace TextAnalyzer

open System.Text.RegularExpressions

module WordTokenizationCounting =
    let private wordPattern = Regex(@"[\p{L}\p{N}][\p{L}\p{N}\p{M}]*(?:['’][\p{L}\p{N}][\p{L}\p{N}\p{M}]*)*")

    let wordsIn (text: string) =
        wordPattern.Matches text
        |> Seq.map (fun wordMatch -> wordMatch.Value.Replace('’', '\'').ToLowerInvariant())
        |> Seq.toList

    let count words = List.length words
