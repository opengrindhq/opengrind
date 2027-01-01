def max_median(lows: list[int], highs: list[int], budget: int) -> int:
    need = (len(lows) + 1) // 2
    base = sum(lows)
    lo, hi = 1, max(highs)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        # Only students whose range reaches mid can be lifted to it, largest lows first.
        reach = sorted((low for low, high in zip(lows, highs) if high >= mid), reverse=True)
        count = len(reach)
        picked = reach[:need]
        lift = sum(max(0, mid - low) for low in picked)
        total = base + lift
        if count >= need and total <= budget:
            lo = mid
        else:
            hi = mid - 1
    return lo
