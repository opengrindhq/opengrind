def count_submatrices(grid: list[list[int]], k: int) -> int:
    width = len(grid[0])
    # column_sums[c] holds the total of the rectangle from the top-left cell down to the last row read, out to column c.
    column_sums = [0] * width
    count = 0
    for r in range(len(grid)):
        running = 0  # the sum of row r so far
        for c in range(width):
            running += grid[r][c]
            above = column_sums[c]
            total = above + running
            column_sums[c] = total
            if total <= k:
                count += 1
    return count
