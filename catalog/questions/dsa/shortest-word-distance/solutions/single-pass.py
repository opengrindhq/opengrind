def shortest_distance(words: list[str], word1: str, word2: str) -> int:
    last1 = last2 = -1
    best = len(words)
    for i, word in enumerate(words):
        if word == word1:
            last1 = i
        elif word == word2:
            last2 = i
        if last1 >= 0 and last2 >= 0:
            gap = abs(last1 - last2)
            best = min(best, gap)
    return best
