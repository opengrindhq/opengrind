def max_diversity(values: list[int], k: int) -> int:
    n = len(values)
    # distinct[j][i] is the number of different values in values[j:i].
    distinct = [[0] * (n + 1) for _ in range(n + 1)]
    for j in range(n):
        seen = set()
        for i in range(j, n):
            seen.add(values[i])
            distinct[j][i + 1] = len(seen)
    # best[i] is the best total for the first i values, or -1 if they can't be split into the parts so far.
    best = [-1] * (n + 1)
    best[0] = 0
    for _ in range(k):
        nxt = [-1] * (n + 1)
        for i in range(1, n + 1):
            for j in range(i):
                if best[j] >= 0:
                    nxt[i] = max(nxt[i], best[j] + distinct[j][i])
        best = nxt
    return best[n]
