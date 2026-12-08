def most_words_found(sentences: list[str]) -> int:
    return max(len(sentence.split()) for sentence in sentences)
