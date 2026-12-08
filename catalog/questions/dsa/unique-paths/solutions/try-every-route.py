def unique_paths(m: int, n: int) -> int:
    def routes(row: int, col: int) -> int:
        if row == m - 1 and col == n - 1:
            return 1
        total = 0
        if row + 1 < m:
            total += routes(row + 1, col)
        if col + 1 < n:
            total += routes(row, col + 1)
        return total

    return routes(0, 0)
