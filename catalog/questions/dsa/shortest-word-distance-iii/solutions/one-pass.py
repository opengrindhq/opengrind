def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    best = len(words)
    last1 = last2 = -1
    for i, word in enumerate(words):
        if word == word1 and word == word2:
            # Same word: measure to its previous place, then record this one.
            if last1 != -1:
                gap = i - last1
                best = min(best, gap)
            last1 = i
        elif word == word1:
            last1 = i
            if last2 != -1:
                gap = i - last2
                best = min(best, gap)
        elif word == word2:
            last2 = i
            if last1 != -1:
                gap = i - last1
                best = min(best, gap)
    return best
