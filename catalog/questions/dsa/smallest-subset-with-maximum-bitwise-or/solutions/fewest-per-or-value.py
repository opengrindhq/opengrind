def min_subset_for_max_or(arr: list[int]) -> int:
    # OR-ing in one more number never removes a bit, so the largest OR takes every number.
    total = 0
    for x in arr:
        total |= x
    size = 1
    while size <= total:
        size <<= 1
    inf = float("inf")
    # best[mask] is the fewest numbers whose OR is exactly mask.
    best = [inf] * size
    best[0] = 0
    for v in set(arr):
        if v == 0:
            continue
        prev = best[:]
        for mask in range(size):
            joined = mask | v
            if prev[mask] + 1 < best[joined]:
                best[joined] = prev[mask] + 1
    return best[total]
