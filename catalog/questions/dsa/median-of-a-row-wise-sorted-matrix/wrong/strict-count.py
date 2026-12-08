import bisect


def matrix_median(matrix: list[list[int]]) -> int:
    # Wrong on purpose: counts only the cells strictly below the guess.
    rows, cols = len(matrix), len(matrix[0])
    need = (rows * cols + 1) // 2
    low = min(row[0] for row in matrix)
    high = max(row[-1] for row in matrix)
    while low < high:
        mid = (low + high) // 2
        count = sum(bisect.bisect_left(row, mid) for row in matrix)
        if count >= need:
            high = mid
        else:
            low = mid + 1
    return low
