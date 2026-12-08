def most_words_found(sentences: list[str]) -> int:
    # Wrong on purpose: the last sentence is never checked.
    most = 0
    for i in range(len(sentences) - 1):
        most = max(most, sentences[i].count(" ") + 1)
    return most
