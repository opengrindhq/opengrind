def max_min_interval_score(values: list[int]) -> list[int]:
    # Wrong on purpose: assumes the best interval must sit on one most common value.
    n = len(values)
    counts = {}
    for v in values:
        counts[v] = counts.get(v, 0) + 1
    return [2 * max(counts.values()) - n, -n]
