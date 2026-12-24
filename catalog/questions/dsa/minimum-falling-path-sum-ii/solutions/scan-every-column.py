def min_falling_path_sum(grid: list[list[int]]) -> int:
    n = len(grid)
    above = [0] * n  # the smallest sum of a path ending at each cell of the row above
    for r, row in enumerate(grid):
        sums = []
        for j in range(n):
            # The smallest sum above, in any column but this one. A one-cell grid has no other column, and needs none.
            from_col = min((k for k in range(n) if k != j), key=lambda k: above[k], default=j)
            total = row[j] + above[from_col]
            sums.append(total)
        above = sums
    answer = min(above)
    return answer
