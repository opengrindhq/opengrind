def minimum_distance(points: list[list[int]]) -> int:
    sums = [x + y for x, y in points]
    diffs = [x - y for x, y in points]
    low_sum, high_sum = sums.index(min(sums)), sums.index(max(sums))
    low_diff, high_diff = diffs.index(min(diffs)), diffs.index(max(diffs))
    # Removing a point that is not an extreme in either list leaves both spreads as they were.
    candidates = {low_sum, high_sum, low_diff, high_diff}
    best = None
    for removed in candidates:
        kept_sums = [s for i, s in enumerate(sums) if i != removed]
        kept_diffs = [d for i, d in enumerate(diffs) if i != removed]
        sum_lo, sum_hi = min(kept_sums), max(kept_sums)
        diff_lo, diff_hi = min(kept_diffs), max(kept_diffs)
        sum_spread = sum_hi - sum_lo
        diff_spread = diff_hi - diff_lo
        widest = max(sum_spread, diff_spread)
        if best is None or widest < best:
            best = widest
    return best
