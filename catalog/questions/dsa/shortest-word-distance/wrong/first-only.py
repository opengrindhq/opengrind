def shortest_distance(words: list[str], word1: str, word2: str) -> int:
    # Wrong on purpose: compares only the first place each word appears.
    return abs(words.index(word1) - words.index(word2))
