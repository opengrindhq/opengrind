def max_median(lows: list[int], highs: list[int], budget: int) -> int:
    need = (len(lows) + 1) // 2
    base = sum(lows)
    for median in range(max(highs), 0, -1):
        # Only students whose range reaches median can be lifted to it, largest lows first.
        reach = sorted((low for low, high in zip(lows, highs) if high >= median), reverse=True)
        count = len(reach)
        picked = reach[:need]
        lift = sum(max(0, median - low) for low in picked)
        total = base + lift
        if count >= need and total <= budget:
            return median
    return 1
