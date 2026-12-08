def most_words_found(sentences: list[str]) -> int:
    most = 0
    for sentence in sentences:
        words = sentence.count(" ") + 1
        most = max(most, words)
    return most
