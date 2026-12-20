def unique_paths(m: int, n: int) -> int:
    def routes(row: int, col: int) -> int:
        # How many routes run from this cell to the finish.
        if row == m - 1 and col == n - 1:
            return 1  # the finish: one route, which stops here
        total = 0
        if row + 1 < m:
            move = "down"
            total += routes(row + 1, col)
        if col + 1 < n:
            move = "right"
            total += routes(row, col + 1)
        return total

    answer = routes(0, 0)  # the start's count is every route
    return answer
