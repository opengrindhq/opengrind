def max_product(words: list[str]) -> int:
    # Wrong on purpose: each word pairs only with the first disjoint word after it.
    sets = [set(w) for w in words]
    best = 0
    n = len(words)
    for i in range(n):
        for j in range(i + 1, n):
            if sets[i].isdisjoint(sets[j]):
                best = max(best, len(words[i]) * len(words[j]))
                break
    return best
