def min_path_cost(grid: list[list[int]]) -> int:
    n, m = len(grid), len(grid[0])
    unreached = float('inf')  # no path from this cell gets to the end

    def go(r, c):
        # The cheapest cost of a path from this cell to the bottom-right corner.
        here = grid[r][c]
        if c == m - 1:
            return here if r == n - 1 else unreached
        ahead = unreached
        for nr in (r - 1, r, r + 1):
            if 0 <= nr < n:
                ahead = min(ahead, go(nr, c + 1))
        return here + ahead

    return go(n - 1, 0)
