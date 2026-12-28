def rotate_matrix_k_times(matrix: list[list[int]], k: int) -> None:
    m, n = len(matrix), len(matrix[0])
    for ring in range(min(m, n) // 2):
        top, bottom, left, right = ring, m - 1 - ring, ring, n - 1 - ring
        cells = [(top, j) for j in range(left, right + 1)]
        cells += [(i, right) for i in range(top + 1, bottom + 1)]
        cells += [(bottom, j) for j in range(right - 1, left - 1, -1)]
        cells += [(i, left) for i in range(bottom - 1, top, -1)]
        size = len(cells)
        shift = k % size
        vals = [matrix[i][j] for i, j in cells]
        for q, (i, j) in enumerate(cells):
            source = (q - shift) % size
            matrix[i][j] = vals[source]
