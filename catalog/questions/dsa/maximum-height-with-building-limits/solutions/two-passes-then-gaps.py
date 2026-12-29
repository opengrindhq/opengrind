def max_building(n: int, restrictions: list[list[int]]) -> int:
    # Building 1 is fixed at height 0, so it joins the limits as well.
    limits = sorted([[1, 0]] + restrictions)
    ids = [building for building, _ in limits]
    caps = [limit for _, limit in limits]
    m = len(ids)
    # A cap may be no more than its left neighbor's cap plus the distance between them, and the same from the right.
    for i in range(1, m):
        climb = ids[i] - ids[i - 1]
        from_left = caps[i - 1] + climb
        caps[i] = min(caps[i], from_left)
    for j in range(m - 2, -1, -1):
        back = ids[j + 1] - ids[j]
        from_right = caps[j + 1] + back
        caps[j] = min(caps[j], from_right)
    # After the last cap the row can climb to the end. Between two caps it peaks where their slopes meet.
    best = caps[-1] + (n - ids[-1])
    for k in range(m - 1):
        left_cap, right_cap = caps[k], caps[k + 1]
        gap = ids[k + 1] - ids[k]
        peak = (left_cap + right_cap + gap) // 2
        best = max(best, peak)
    return best
