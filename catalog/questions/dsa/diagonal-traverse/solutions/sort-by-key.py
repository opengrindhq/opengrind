def find_diagonal_order(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    # Sort on the diagonal number first. Inside a diagonal, rows go up on odd diagonals and down on even ones.
    cells = [(i + j, i if (i + j) % 2 == 1 else -i, mat[i][j]) for i in range(m) for j in range(n)]
    cells.sort()
    return [value for _, _, value in cells]
