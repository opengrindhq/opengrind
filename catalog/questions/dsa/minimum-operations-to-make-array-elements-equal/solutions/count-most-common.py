def min_operations(arr: list[int]) -> int:
    counts = {}
    best = 0
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
        best = max(best, counts[x])
    return len(arr) - best
