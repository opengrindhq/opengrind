def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    # Wrong on purpose: when the two words are the same, the word1 branch always wins,
    # so no place is ever compared with an earlier one.
    best = len(words)
    last1 = last2 = -1
    for i, w in enumerate(words):
        if w == word1:
            if last2 != -1:
                best = min(best, i - last2)
            last1 = i
        elif w == word2:
            if last1 != -1:
                best = min(best, i - last1)
            last2 = i
    return best
