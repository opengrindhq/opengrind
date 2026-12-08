def count_pairs(arr: list[int]) -> int:
    # Wrong on purpose: every value counts its partners, so each pair is counted from both sides.
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    return sum(times * counts.get(-v, 0) for v, times in counts.items())
