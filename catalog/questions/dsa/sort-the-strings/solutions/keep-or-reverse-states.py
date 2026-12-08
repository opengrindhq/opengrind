def min_reverse_cost(words: list[str], costs: list[int]) -> int:
    INF = 1 << 62
    n = len(words)
    flipped = [w[::-1] for w in words]
    best = [0, costs[0]]
    for i in range(1, n):
        forms = [(words[i], 0), (flipped[i], costs[i])]
        current = [INF, INF]
        for s, (word, add) in enumerate(forms):
            for t in range(2):
                if best[t] == INF:
                    continue
                prev = words[i - 1] if t == 0 else flipped[i - 1]
                if prev <= word:
                    current[s] = min(current[s], best[t] + add)
        best = current
    result = min(best)
    return -1 if result == INF else result
