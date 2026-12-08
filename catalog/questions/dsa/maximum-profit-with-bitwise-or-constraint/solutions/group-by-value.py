def max_profit(a: list[int], b: list[int], k: int) -> int:
    total = [0] * 1024
    for x, y in zip(a, b):
        total[x] += y
    # best[o] is the largest sum reachable with OR exactly o, or -1 if no choice gives o.
    best = [-1] * 1024
    best[0] = 0
    for v in range(1024):
        if v > k or total[v] == 0:
            continue
        new = best[:]
        for o in range(k + 1):
            if best[o] >= 0:
                t = o | v
                if t <= k and best[o] + total[v] > new[t]:
                    new[t] = best[o] + total[v]
        best = new
    return max(best[:k + 1])
