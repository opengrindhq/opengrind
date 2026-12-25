def most_words_found(sentences: list[str]) -> int:
    most = 0
    for sentence in sentences:
        pieces = sentence.split()  # a new list, one item for each word
        words = len(pieces)
        most = max(most, words)
    return most
