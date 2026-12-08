def min_split_cost(task_ids: list[int], k: int) -> int:
    n = len(task_ids)
    last_seen = {}
    prev = [-1] * n
    for r, t in enumerate(task_ids):
        prev[r] = last_seen.get(t, -1)
        last_seen[t] = r
    # cost[l][r] is the cost of the segment from l to r, extended one event at a time.
    cost = [[0] * n for _ in range(n)]
    for l in range(n):
        running = 0
        for r in range(l, n):
            if prev[r] >= l:
                running += r - prev[r]
            cost[l][r] = running
    INF = float('inf')
    # layer[m] is the cheapest split of the first m events into the segments counted so far.
    layer = [INF] * (n + 1)
    for m in range(1, n + 1):
        layer[m] = cost[0][m - 1]
    for j in range(2, k + 1):
        nxt = [INF] * (n + 1)

        def fill(lo, hi, opt_lo, opt_hi):
            if lo > hi:
                return
            mid = (lo + hi) // 2
            best_val, best_s = INF, opt_lo
            for s in range(opt_lo, min(opt_hi, mid - 1) + 1):
                v = layer[s] + cost[s][mid - 1]
                if v < best_val:
                    best_val, best_s = v, s
            nxt[mid] = best_val
            fill(lo, mid - 1, opt_lo, best_s)
            fill(mid + 1, hi, best_s, opt_hi)

        fill(j, n, j - 1, n - 1)
        layer = nxt
    return layer[n]
