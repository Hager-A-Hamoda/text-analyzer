namespace TextAnalyzer

module AverageSentenceMetrics =
    let averageWordsPerSentence wordCount sentenceCount =
        match sentenceCount with
        | 0 -> 0.0
        | count -> float wordCount / float count
