import bisect


def max_depth(arr: list[int]) -> int:
    # Wrong on purpose: depth from the nearest smaller earlier value only.
    inserted = []
    depth = {}
    best = 0
    for x in arr:
        i = bisect.bisect_left(inserted, x)
        d = 1
        if i > 0:
            d = depth[inserted[i - 1]] + 1
        bisect.insort(inserted, x)
        depth[x] = d
        best = max(best, d)
    return best
