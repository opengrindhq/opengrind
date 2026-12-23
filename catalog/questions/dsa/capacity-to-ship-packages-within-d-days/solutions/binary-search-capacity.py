def ship_within_days(weights: list[int], days: int) -> int:
    total = sum(weights)
    lo, hi = max(weights), total
    while lo < hi:
        mid = (lo + hi) // 2
        # Count the days that greedy loading needs at capacity mid.
        used, load = 1, 0
        for w in weights:
            if load + w > mid:
                used += 1
                load = 0
            load += w
        if used <= days:
            hi = mid  # mid fits, so every larger capacity does too; mid may still be the smallest
        else:
            lo = mid + 1  # mid needs too many days, so every smaller capacity does too
    return lo
