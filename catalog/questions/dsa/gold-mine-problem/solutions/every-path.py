def max_gold(mine: list[list[int]]) -> int:
    n = len(mine)
    m = len(mine[0])

    def go(r, c):
        # The most gold on a path from this cell to the last column.
        here = mine[r][c]
        if c == m - 1:
            return here
        ahead = 0
        for nr in (r - 1, r, r + 1):
            if 0 <= nr < n:
                ahead = max(ahead, go(nr, c + 1))
        return here + ahead

    return max(go(r, 0) for r in range(n))
