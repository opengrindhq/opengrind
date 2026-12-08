def min_jump_cost(a: list[int], b: list[int], k: int) -> int:
    LIMIT = 10000
    INF = 10 ** 18
    size = 4 * (LIMIT + 1)
    slope = [0] * size
    icept = [INF] * size

    def add_line(m, c):
        node, lo, hi = 1, 0, LIMIT
        while True:
            mid = (lo + hi) // 2
            if m * mid + c < slope[node] * mid + icept[node]:
                m, slope[node] = slope[node], m
                c, icept[node] = icept[node], c
            if lo == hi:
                return
            if m * lo + c < slope[node] * lo + icept[node]:
                node, hi = 2 * node, mid
            elif m * hi + c < slope[node] * hi + icept[node]:
                node, lo = 2 * node + 1, mid + 1
            else:
                return

    def lowest_at(x):
        node, lo, hi = 1, 0, LIMIT
        res = INF
        while True:
            res = min(res, slope[node] * x + icept[node])
            if lo == hi:
                return res
            mid = (lo + hi) // 2
            if x <= mid:
                node, hi = 2 * node, mid
            else:
                node, lo = 2 * node + 1, mid + 1

    n = len(a)
    best = [INF] * n
    best[0] = 0
    for _ in range(k):
        slope[:] = [0] * size
        icept[:] = [INF] * size
        nxt = best[:]
        for j in range(n):
            if j > 0:
                q = lowest_at(a[j])
                if q < INF:
                    nxt[j] = min(nxt[j], q + a[j] * a[j] + b[j])
            if best[j] < INF:
                add_line(-2 * a[j], best[j] + a[j] * a[j])
        best = nxt
    return best[n - 1]
