def minimum_cost(target, words, costs):
    n = len(target)
    INF = float("inf")
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building the first i letters
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        for word, price in zip(words, costs):
            end = start + len(word)
            total = best[start] + price
            if end <= n and total < best[end] and target.startswith(word, start):
                best[end] = total
    return best[n] if best[n] != INF else -1
