def count_pairs(arr: list[int]) -> int:
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    total = 0
    for value, times in counts.items():
        if value > 0:
            negatives = counts.get(-value, 0)
            pairs = times * negatives
            total += pairs
    return total
