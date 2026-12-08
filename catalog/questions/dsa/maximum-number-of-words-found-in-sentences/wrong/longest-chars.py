def most_words_found(sentences: list[str]) -> int:
    # Wrong on purpose: the sentence with the most characters is assumed to have the most words.
    longest = max(sentences, key=len)
    return longest.count(" ") + 1
