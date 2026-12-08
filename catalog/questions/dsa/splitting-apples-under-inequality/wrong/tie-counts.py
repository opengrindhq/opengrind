def count_splits(a: int, b: int, c: int) -> int:
    # Wrong on purpose: ties are counted, so the bound is one too low for even totals.
    low = max(0, (b + c - a + 1) // 2)
    return max(0, c - low + 1)
