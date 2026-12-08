def count_cells(n: int, q: int) -> int:
    low = max(1, q - n)
    high = min(n, q - 1)
    return high - low + 1
