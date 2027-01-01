def count_submatrices(grid: list[list[int]], k: int) -> int:
    count = 0
    for bottom in range(len(grid)):
        for right in range(len(grid[0])):
            # Add up the rectangle that ends at row bottom, column right.
            total = 0
            for r in range(bottom + 1):
                for c in range(right + 1):
                    total += grid[r][c]
            if total <= k:
                count += 1
    return count
