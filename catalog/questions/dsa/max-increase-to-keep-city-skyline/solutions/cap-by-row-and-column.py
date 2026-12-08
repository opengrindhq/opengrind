def max_increase_keeping_skyline(grid: list[list[int]]) -> int:
    n = len(grid)
    # The outline from north and south is set by each column's tallest building; from east and west by each row's.
    row_max = [max(row) for row in grid]
    col_max = [max(grid[r][c] for r in range(n)) for c in range(n)]
    total = 0
    for r in range(n):
        for c in range(n):
            # A building may grow to the lower of its row's and its column's tallest, and no further.
            total += min(row_max[r], col_max[c]) - grid[r][c]
    return total
