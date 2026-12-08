def shortest_distance(words: list[str], word1: str, word2: str) -> int:
    # Wrong on purpose: measures only when word2 appears, from the last word1 seen.
    best = len(words)
    last1 = -1
    for i, word in enumerate(words):
        if word == word1:
            last1 = i
        elif word == word2 and last1 >= 0:
            best = min(best, i - last1)
    return best
