namespace TextAnalyzer

open System
open System.Text.RegularExpressions

module ParagraphSentenceDetection =
    let private paragraphBreak = Regex(@"\n(?:[^\S\n]*\n)+")
    let private sentenceBreak = Regex(@"[.!?]+")

    let paragraphs (text: string) =
        let normalizedText = text.ReplaceLineEndings("\n")
        paragraphBreak.Split normalizedText
        |> Seq.filter (fun paragraph -> not (String.IsNullOrWhiteSpace paragraph))
        |> Seq.toList

    let sentences (paragraph: string) = sentenceBreak.Split paragraph |> Array.toList
