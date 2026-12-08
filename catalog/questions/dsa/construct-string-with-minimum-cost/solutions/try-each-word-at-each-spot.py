def minimum_cost(target, words, costs):
    n = len(target)
    INF = float("inf")
    best = [INF] * (n + 1)
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        for word, cost in zip(words, costs):
            end = start + len(word)
            if end <= n and best[start] + cost < best[end] and target.startswith(word, start):
                best[end] = best[start] + cost
    return best[n] if best[n] != INF else -1
