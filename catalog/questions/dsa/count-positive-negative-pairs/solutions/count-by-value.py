def count_pairs(arr: list[int]) -> int:
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    total = 0
    for v, times in counts.items():
        if v > 0:
            total += times * counts.get(-v, 0)
    return total
