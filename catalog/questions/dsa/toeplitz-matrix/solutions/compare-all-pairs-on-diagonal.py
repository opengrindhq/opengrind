def is_toeplitz_matrix(matrix: list[list[int]]) -> bool:
    # Column minus row is the same for every cell on one diagonal, so it names the diagonal.
    diagonals: dict[int, list[int]] = {}
    for i, row in enumerate(matrix):
        for j, value in enumerate(row):
            diagonals.setdefault(j - i, []).append(value)
    for d, values in diagonals.items():
        for a in values:
            for b in values:
                if a != b:
                    return False
    return True
