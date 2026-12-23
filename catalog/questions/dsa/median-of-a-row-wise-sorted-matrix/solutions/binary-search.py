import bisect


def matrix_median(matrix: list[list[int]]) -> int:
    rows, cols = len(matrix), len(matrix[0])
    need = (rows * cols + 1) // 2  # the median is this many cells into the sorted order
    low = min(row[0] for row in matrix)
    high = max(row[-1] for row in matrix)
    while low < high:
        mid = (low + high) // 2
        # Each row is sorted, so one search finds where its cells at most mid end.
        count = sum(bisect.bisect_right(row, mid) for row in matrix)
        if count >= need:
            high = mid  # mid may be the median
        else:
            low = mid + 1
    return low
