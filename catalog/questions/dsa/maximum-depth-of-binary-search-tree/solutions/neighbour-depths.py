def max_depth(arr: list[int]) -> int:
    n = len(arr)
    # Values 0 and n + 1 are sentinels for 'no neighbour on this side'.
    prv = list(range(-1, n + 1))
    nxt = list(range(1, n + 3))
    before = [0] * (n + 2)
    after = [0] * (n + 2)
    # Delete from the back: when a value is removed, its neighbours are the ones inserted before it.
    for last in reversed(arr):
        lo, hi = prv[last], nxt[last]
        before[last] = lo
        after[last] = hi
        nxt[lo] = hi
        prv[hi] = lo
    depth = [0] * (n + 2)
    best = 0
    for x in arr:
        small, large = before[x], after[x]
        depth[x] = 1 + max(depth[small], depth[large])
        best = max(best, depth[x])
    return best
