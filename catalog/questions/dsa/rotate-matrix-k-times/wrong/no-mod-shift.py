def rotate_matrix_k_times(matrix: list[list[int]], k: int) -> None:
    # Wrong on purpose: shifts each ring by K with slicing and never reduces K modulo the ring length.
    m, n = len(matrix), len(matrix[0])
    for t in range(min(m, n) // 2):
        top, bottom, left, right = t, m - 1 - t, t, n - 1 - t
        cells = [(top, j) for j in range(left, right + 1)]
        cells += [(i, right) for i in range(top + 1, bottom + 1)]
        cells += [(bottom, j) for j in range(right - 1, left - 1, -1)]
        cells += [(i, left) for i in range(bottom - 1, top, -1)]
        vals = [matrix[i][j] for i, j in cells]
        shifted = vals[-k:] + vals[:-k]
        for (i, j), v in zip(cells, shifted):
            matrix[i][j] = v
