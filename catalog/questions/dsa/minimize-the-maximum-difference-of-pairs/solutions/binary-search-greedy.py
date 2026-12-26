def minimize_max(nums: list[int], p: int) -> int:
    values = sorted(nums)
    low, high = 0, values[-1] - values[0]
    while low < high:
        limit = (low + high) // 2
        # Pair each value with the next one whenever their gap fits. No other choice makes more pairs.
        pairs = 0
        i = 0
        while i + 1 < len(values):
            left = values[i]
            right = values[i + 1]
            gap = right - left
            if gap <= limit:
                pairs += 1
                i += 2  # both values are used
            else:
                i += 1
        if pairs >= p:
            high = limit  # every bigger limit works too; this one may still be the smallest
        else:
            low = limit + 1  # too small, so every smaller limit is too
    return low
