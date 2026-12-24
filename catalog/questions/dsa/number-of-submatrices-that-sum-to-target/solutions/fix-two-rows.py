def num_submatrix_sum_target(matrix: list[list[int]], target: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    count = 0
    for top in range(rows):
        column_sums = [0] * cols
        for bottom in range(top, rows):
            for c in range(cols):
                column_sums[c] += matrix[bottom][c]
            # A block with exactly these rows is now a run of column_sums. A run sums to target
            # when the running total before it sits exactly target below the one at its end.
            seen = {0: 1}  # running total -> times it came up; 0 is the empty start
            running = 0
            for right in range(cols):
                running += column_sums[right]
                need = running - target
                found = seen.get(need, 0)
                count += found
                seen[running] = seen.get(running, 0) + 1
    return count
