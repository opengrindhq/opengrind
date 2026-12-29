def min_jump_cost(a: list[int], b: list[int], k: int) -> int:
    LIMIT = max(a)  # nobody asks about a greater height
    INF = float("inf")
    size = 4 * (LIMIT + 1)
    # Box 1 covers heights 0 to LIMIT. Boxes 2 * node and 2 * node + 1 cover its two halves.
    # Each box keeps one line, slope * x + icept.
    slope = [0] * size
    icept = [INF] * size

    def add_line(m, c):
        node, lo, hi = 1, 0, LIMIT
        while True:
            mid = (lo + hi) // 2
            held = slope[node] * mid + icept[node]
            fresh = m * mid + c
            if fresh < held:
                m, slope[node] = slope[node], m
                c, icept[node] = icept[node], c
            # m, c is now the line that lost at mid. It can still win on one side only.
            if lo == hi:
                return
            wins_left = m * lo + c < slope[node] * lo + icept[node]
            wins_right = m * hi + c < slope[node] * hi + icept[node]
            if wins_left:
                node, hi = 2 * node, mid
            elif wins_right:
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
    for jump in range(1, k + 1):
        slope[:] = [0] * size
        icept[:] = [INF] * size
        nxt = best[:]
        for j in range(n):
            height = a[j]
            if j > 0:
                lowest = lowest_at(height)
                if lowest < INF:
                    cost = lowest + height * height + b[j]
                    nxt[j] = min(nxt[j], cost)
            if best[j] < INF:
                add_line(-2 * height, best[j] + height * height)
        best = nxt
    return best[n - 1]
