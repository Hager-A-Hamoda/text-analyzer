namespace TextAnalyzer

open System.Windows.Forms

module ResultsPresentationReset =
    let clearResults (values: Label list) (frequencyGrid: DataGridView) =
        for value in values do value.Text <- "—"
        frequencyGrid.Rows.Clear()

    let presentResult (result: TextAnalysis.AnalysisResult) (values: Label list) (frequencyGrid: DataGridView) =
        match values with
        | [ wordCount; sentenceCount; paragraphCount; averageLength ] ->
            wordCount.Text <- string result.WordCount
            sentenceCount.Text <- string result.SentenceCount
            paragraphCount.Text <- string result.ParagraphCount
            averageLength.Text <- sprintf "%.2f" result.AverageSentenceLength
        | _ -> invalidArg "values" "Expected word, sentence, paragraph, and average labels."

        frequencyGrid.Rows.Clear()
        for word, count in result.WordFrequencies |> Seq.truncate 10 do
            frequencyGrid.Rows.Add(box word, box count) |> ignore
        frequencyGrid.ClearSelection()
