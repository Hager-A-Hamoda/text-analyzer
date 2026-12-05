namespace TextAnalyzer

module WordFrequencyRanking =
    let rank words =
        words
        |> Seq.countBy id
        |> Seq.sortBy (fun (word, count) -> -count, word)
        |> Seq.toList
