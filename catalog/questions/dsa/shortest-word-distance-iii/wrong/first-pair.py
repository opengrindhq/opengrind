def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    # Wrong on purpose: only the first place of each word is ever used.
    first1 = words.index(word1)
    if word1 == word2:
        return words.index(word1, first1 + 1) - first1
    return abs(first1 - words.index(word2))
