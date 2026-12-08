def max_coins(grid: list[list[int]]) -> int:
    # Wrong on purpose: solves each row as its own line and adds the two answers.
    def row_best(row: list[int]) -> int:
        free, busy = 0, 0
        for value in row:
            free, busy = max(free, busy), free + value
        return max(free, busy)
    return row_best(grid[0]) + row_best(grid[1])
