def max_gold(mine: list[list[int]]) -> int:
    n = len(mine)
    m = len(mine[0])
    best = [mine[r][0] for r in range(n)]
    for c in range(1, m):
        nxt = []
        for r in range(n):
            prev = best[r]
            if r > 0:
                prev = max(prev, best[r - 1])
            if r + 1 < n:
                prev = max(prev, best[r + 1])
            nxt.append(prev + mine[r][c])
        best = nxt
    return max(best)
