def max_building(n: int, restrictions: list[list[int]]) -> int:
    # Wrong on purpose: only the pass from the left lowers the limits.
    limits = sorted([[1, 0]] + restrictions)
    ids = [building for building, _ in limits]
    caps = [limit for _, limit in limits]
    for k in range(1, len(ids)):
        caps[k] = min(caps[k], caps[k - 1] + ids[k] - ids[k - 1])
    best = caps[-1] + (n - ids[-1])
    for k in range(len(ids) - 1):
        gap = ids[k + 1] - ids[k]
        best = max(best, (caps[k] + caps[k + 1] + gap) // 2)
    return best
