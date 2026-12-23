def top_k_frequent(words: list[str], k: int) -> list[str]:
    counts = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1

    def key(word):
        return (-counts[word], word)  # higher count first, then alphabetical order

    ranked = sorted(counts, key=key)
    chosen = []
    for word in ranked[:k]:
        chosen.append(word)
    return chosen
