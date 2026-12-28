def min_reverse_cost(words: list[str], costs: list[int]) -> int:
    INF = float("inf")
    flipped = [w[::-1] for w in words]
    best = [0, costs[0]]  # cheapest totals: this word kept, this word reversed
    for i in range(1, len(words)):
        before = [words[i - 1], flipped[i - 1]]
        forms = [(words[i], 0), (flipped[i], costs[i])]
        current = [INF, INF]
        for s, (word, add) in enumerate(forms):
            kept_fits = before[0] <= word
            reversed_fits = before[1] <= word
            start = min(best[0] if kept_fits else INF, best[1] if reversed_fits else INF)
            total = start + add
            current[s] = total
        best = current
    result = min(best)
    return -1 if result == INF else result
