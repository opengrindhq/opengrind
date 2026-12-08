def kth_smallest(matrix: list[list[int]], k: int) -> int:
    values = sorted(v for row in matrix for v in row)
    return values[k - 1]
