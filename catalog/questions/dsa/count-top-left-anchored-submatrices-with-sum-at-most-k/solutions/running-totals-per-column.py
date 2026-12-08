def count_submatrices(grid: list[list[int]], k: int) -> int:
    width = len(grid[0])
    # column_sums[c] holds the total of the rectangle from the top-left cell down to the current row, out to column c.
    column_sums = [0] * width
    count = 0
    for row in grid:
        running = 0
        for c in range(width):
            running += row[c]
            column_sums[c] += running
            if column_sums[c] <= k:
                count += 1
    return count
