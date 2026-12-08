def num_submatrix_sum_target(matrix: list[list[int]], target: int) -> int:
    # Wrong on purpose: blocks that fit inside a single row are never counted.
    rows, cols = len(matrix), len(matrix[0])
    count = 0
    for top in range(rows):
        column_sums = [0] * cols
        for bottom in range(top, rows):
            for c in range(cols):
                column_sums[c] += matrix[bottom][c]
            if bottom == top:
                continue
            seen = {0: 1}
            running = 0
            for total in column_sums:
                running += total
                count += seen.get(running - target, 0)
                seen[running] = seen.get(running, 0) + 1
    return count
