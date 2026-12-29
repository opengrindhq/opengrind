def min_jump_cost(a: list[int], b: list[int], k: int) -> int:
    INF = float("inf")
    n = len(a)
    best = [INF] * n  # best[i]: cheapest way to stand on i with the jumps allowed so far
    best[0] = 0
    for jump in range(1, k + 1):
        nxt = best[:]  # using fewer jumps is still allowed
        for j in range(1, n):
            gaps = [(a[i] - a[j]) ** 2 for i in range(j)]
            offers = [best[i] + gaps[i] + b[j] for i in range(j)]
            nxt[j] = min(best[j], min(offers))
        best = nxt
    return best[n - 1]
