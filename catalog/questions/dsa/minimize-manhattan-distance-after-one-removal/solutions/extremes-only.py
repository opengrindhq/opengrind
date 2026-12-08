def minimum_distance(points: list[list[int]]) -> int:
    sums = [x + y for x, y in points]
    diffs = [x - y for x, y in points]
    # Removing a point that is not an extreme in either list leaves both spreads as they were.
    candidates = {sums.index(max(sums)), sums.index(min(sums)), diffs.index(max(diffs)), diffs.index(min(diffs))}
    best = None
    for removed in candidates:
        kept_sums = [s for i, s in enumerate(sums) if i != removed]
        kept_diffs = [d for i, d in enumerate(diffs) if i != removed]
        widest = max(max(kept_sums) - min(kept_sums), max(kept_diffs) - min(kept_diffs))
        if best is None or widest < best:
            best = widest
    return best
