def count_splits(a: int, b: int, c: int) -> int:
    total = b + c - a
    low = 0 if total < 0 else total // 2 + 1
    return max(0, c - low + 1)
