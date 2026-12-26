def count_pairs(arr: list[int]) -> int:
    # Wrong on purpose: negative values take a turn too, so each pair is counted twice.
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    total = 0
    for value, times in counts.items():
        negatives = counts.get(-value, 0)
        pairs = times * negatives
        total += pairs
    return total
