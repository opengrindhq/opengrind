def most_words_found(sentences: list[str]) -> int:
    most = 0
    for sentence in sentences:
        spaces = sentence.count(" ")
        words = spaces + 1  # the first word has no space before it
        most = max(most, words)
    return most
