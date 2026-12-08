def kth_smallest(arrays: list[list[int]], k: int) -> int:
    values = [v for arr in arrays for v in arr]
    values.sort()
    return values[k - 1]
