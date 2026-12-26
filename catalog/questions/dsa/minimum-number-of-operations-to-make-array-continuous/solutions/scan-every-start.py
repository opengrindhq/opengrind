def min_operations(nums: list[int]) -> int:
    n = len(nums)
    values = set(nums)  # a repeat can't stay, so each value counts once
    best = 0
    # Try each value as the smallest one kept, and count every value inside the run that starts there.
    for low in values:
        high = low + n - 1
        kept = 0
        for value in values:
            if low <= value <= high:
                kept += 1
        best = max(best, kept)
    return n - best
