def count_submatrices(grid: list[list[int]], k: int) -> int:
    # Wrong on purpose: a rectangle whose total is exactly k is left out.
    width = len(grid[0])
    column_sums = [0] * width
    count = 0
    for row in grid:
        running = 0
        for c in range(width):
            running += row[c]
            column_sums[c] += running
            if column_sums[c] < k:
                count += 1
    return count
