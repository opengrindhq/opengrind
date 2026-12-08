def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    best = len(words)
    last1 = last2 = -1
    for i, w in enumerate(words):
        if w == word1 and w == word2:
            # Same word: the closest partner is its previous place.
            if last1 != -1:
                best = min(best, i - last1)
            last1 = i
        elif w == word1:
            last1 = i
            if last2 != -1:
                best = min(best, i - last2)
        elif w == word2:
            last2 = i
            if last1 != -1:
                best = min(best, i - last1)
    return best
