def max_resources(starts: list[int], ends: list[int], counts: list[int]) -> int:
    best = 0
    for t in starts:
        total = 0
        for s, e, c in zip(starts, ends, counts):
            if s <= t < e:
                total += c
        best = max(best, total)
    return best
