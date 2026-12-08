def max_product(words: list[str]) -> int:
    best = 0
    n = len(words)
    for i in range(n):
        for j in range(i + 1, n):
            if set(words[i]).isdisjoint(set(words[j])):
                best = max(best, len(words[i]) * len(words[j]))
    return best
