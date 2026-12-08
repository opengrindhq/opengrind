def max_gold(mine: list[list[int]]) -> int:
    n = len(mine)
    m = len(mine[0])

    def go(r, c):
        here = mine[r][c]
        if c == m - 1:
            return here
        best = 0
        for nr in (r - 1, r, r + 1):
            if 0 <= nr < n:
                best = max(best, go(nr, c + 1))
        return here + best

    return max(go(r, 0) for r in range(n))
