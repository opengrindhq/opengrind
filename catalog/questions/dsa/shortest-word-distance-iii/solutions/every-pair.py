def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    first = [i for i, w in enumerate(words) if w == word1]
    second = [i for i, w in enumerate(words) if w == word2]
    best = len(words)
    for i in first:
        for j in second:
            if i != j:
                best = min(best, abs(i - j))
    return best
