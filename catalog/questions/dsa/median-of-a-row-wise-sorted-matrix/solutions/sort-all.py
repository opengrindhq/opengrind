def matrix_median(matrix: list[list[int]]) -> int:
    cells = []
    for row in matrix:
        cells.extend(row)
    values = sorted(cells)
    middle = len(values) // 2  # positions count from 0, and the number of cells is odd
    return values[middle]
