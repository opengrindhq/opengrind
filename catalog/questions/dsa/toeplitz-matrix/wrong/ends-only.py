def is_toeplitz_matrix(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: each diagonal is checked only at its first and last cell.
    rows, cols = len(matrix), len(matrix[0])
    starts = [(0, j) for j in range(cols)] + [(i, 0) for i in range(1, rows)]
    for si, sj in starts:
        steps = min(rows - si, cols - sj) - 1
        if matrix[si][sj] != matrix[si + steps][sj + steps]:
            return False
    return True
