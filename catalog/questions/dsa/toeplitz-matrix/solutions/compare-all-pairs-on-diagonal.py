def is_toeplitz_matrix(matrix: list[list[int]]) -> bool:
    diagonals: dict[int, list[int]] = {}
    for i, row in enumerate(matrix):
        for j, value in enumerate(row):
            diagonals.setdefault(j - i, []).append(value)
    for values in diagonals.values():
        for a in values:
            for b in values:
                if a != b:
                    return False
    return True
