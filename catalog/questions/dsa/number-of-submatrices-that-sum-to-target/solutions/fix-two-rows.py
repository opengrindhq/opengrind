def num_submatrix_sum_target(matrix: list[list[int]], target: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    count = 0
    for top in range(rows):
        column_sums = [0] * cols
        for bottom in range(top, rows):
            for c in range(cols):
                column_sums[c] += matrix[bottom][c]
            # Count runs of columns whose total is target: a run matches when an earlier running total
            # sits exactly target below the current one.
            seen = {0: 1}
            running = 0
            for total in column_sums:
                running += total
                count += seen.get(running - target, 0)
                seen[running] = seen.get(running, 0) + 1
    return count
