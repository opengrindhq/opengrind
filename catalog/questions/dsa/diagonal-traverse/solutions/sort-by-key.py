def find_diagonal_order(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    # The key: the diagonal number, then the row, counted down the rows on odd diagonals and up them on even ones.
    cells = [(i + j, i if (i + j) % 2 == 1 else -i, mat[i][j]) for i in range(m) for j in range(n)]
    cells.sort()
    out = []
    for d, row_key, value in cells:
        out.append(value)
    return out
