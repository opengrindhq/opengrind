def max_depth(arr: list[int]) -> int:
    n = len(arr)
    # Values 0 and n + 1 are sentinels for 'no neighbour on this side'.
    prv = list(range(-1, n + 1))
    nxt = list(range(1, n + 3))
    before = [0] * (n + 2)
    after = [0] * (n + 2)
    # Delete from the back: when x is removed, its neighbours are the ones inserted before it.
    for x in reversed(arr):
        before[x] = prv[x]
        after[x] = nxt[x]
        nxt[prv[x]] = nxt[x]
        prv[nxt[x]] = prv[x]
    depth = [0] * (n + 2)
    best = 0
    for x in arr:
        depth[x] = 1 + max(depth[before[x]], depth[after[x]])
        best = max(best, depth[x])
    return best
