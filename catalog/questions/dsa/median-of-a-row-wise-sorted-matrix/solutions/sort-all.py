def matrix_median(matrix: list[list[int]]) -> int:
    values = sorted(value for row in matrix for value in row)
    return values[len(values) // 2]
