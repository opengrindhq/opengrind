def min_subset_for_max_or(arr: list[int]) -> int:
    total = 0
    for v in arr:
        total |= v
    size = 1
    while size <= total:
        size <<= 1
    inf = len(arr) + 1
    best = [inf] * size
    best[0] = 0
    for v in set(arr):
        if v == 0:
            continue
        prev = best[:]
        for mask in range(size):
            nm = mask | v
            if prev[mask] + 1 < best[nm]:
                best[nm] = prev[mask] + 1
    return best[total]
