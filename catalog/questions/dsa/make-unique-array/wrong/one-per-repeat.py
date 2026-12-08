def min_removals(arr: list[int]) -> int:
    # Wrong on purpose: one removal per value that repeats, ignoring extra copies.
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    return sum(1 for c in counts.values() if c > 1)
