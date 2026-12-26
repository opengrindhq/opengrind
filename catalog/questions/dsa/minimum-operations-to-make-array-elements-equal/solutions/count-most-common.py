def min_operations(arr: list[int]) -> int:
    counts = {}
    best = 0
    for x in arr:
        c = counts.get(x, 0) + 1
        counts[x] = c
        best = max(best, c)
    # Keep the copies of the most common value. Change every other element once.
    return len(arr) - best
