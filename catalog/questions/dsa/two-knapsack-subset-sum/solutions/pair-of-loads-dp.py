def max_packed_weight(arr: list[int], w1: int, w2: int) -> int:
    # reach[a][b] is True when some items fill the first knapsack to a and the second to b.
    reach = [[False] * (w2 + 1) for _ in range(w1 + 1)]
    reach[0][0] = True
    for x in arr:
        # Walk the fills downward so each item is used at most once.
        for a in range(w1, -1, -1):
            for b in range(w2, -1, -1):
                if (a >= x and reach[a - x][b]) or (b >= x and reach[a][b - x]):
                    reach[a][b] = True
    best = 0
    for first in range(w1 + 1):
        for second in range(w2 + 1):
            if reach[first][second]:
                best = max(best, first + second)
    return best
