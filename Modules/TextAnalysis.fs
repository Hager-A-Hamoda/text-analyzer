namespace TextAnalyzer

module TextAnalysis =
    type AnalysisResult =
        { WordCount: int
          SentenceCount: int
          ParagraphCount: int
          WordFrequencies: (string * int) list
          AverageSentenceLength: float }

    let analyze text =
        let paragraphs = ParagraphSentenceDetection.paragraphs text
        let sentenceWords =
            paragraphs
            |> Seq.collect ParagraphSentenceDetection.sentences
            |> Seq.map WordTokenizationCounting.wordsIn
            |> Seq.filter (fun words -> not (List.isEmpty words))
            |> Seq.toList
        let words = List.concat sentenceWords
        let wordCount = WordTokenizationCounting.count words
        let sentenceCount = List.length sentenceWords
        { WordCount = wordCount
          SentenceCount = sentenceCount
          ParagraphCount = List.length paragraphs
          WordFrequencies = WordFrequencyRanking.rank words
          AverageSentenceLength = AverageSentenceMetrics.averageWordsPerSentence wordCount sentenceCount }
