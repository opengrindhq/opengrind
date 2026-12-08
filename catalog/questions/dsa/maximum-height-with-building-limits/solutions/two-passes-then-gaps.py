def max_building(n: int, restrictions: list[list[int]]) -> int:
    # Building 1 is fixed at height 0, so it joins the limits as well.
    limits = sorted([[1, 0]] + restrictions)
    ids = [building for building, _ in limits]
    caps = [limit for _, limit in limits]
    m = len(ids)
    # Each cap may be no more than its left neighbour's cap plus the distance between them, and the same from the right.
    for k in range(1, m):
        caps[k] = min(caps[k], caps[k - 1] + ids[k] - ids[k - 1])
    for k in range(m - 2, -1, -1):
        caps[k] = min(caps[k], caps[k + 1] + ids[k + 1] - ids[k])
    best = caps[-1] + (n - ids[-1])
    for k in range(m - 1):
        gap = ids[k + 1] - ids[k]
        best = max(best, (caps[k] + caps[k + 1] + gap) // 2)
    return best
