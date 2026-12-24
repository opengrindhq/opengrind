def kth_smallest(matrix: list[list[int]], k: int) -> int:
    cells = []
    for row in matrix:
        cells.extend(row)
    values = sorted(cells)
    position = k - 1  # places are counted from 1, positions from 0
    return values[position]
