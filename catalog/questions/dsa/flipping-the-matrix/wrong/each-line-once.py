def max_top_left_sum(matrix: list[list[int]]) -> int:
    # Wrong on purpose: each row, then each column, is decided once, by which of its halves adds up to more.
    grid = [row[:] for row in matrix]
    size = len(grid)
    half = size // 2
    for i in range(size):
        if sum(grid[i][half:]) > sum(grid[i][:half]):
            grid[i].reverse()
    for j in range(size):
        column = [grid[i][j] for i in range(size)]
        if sum(column[half:]) > sum(column[:half]):
            column.reverse()
            for i in range(size):
                grid[i][j] = column[i]
    return sum(grid[i][j] for i in range(half) for j in range(half))
