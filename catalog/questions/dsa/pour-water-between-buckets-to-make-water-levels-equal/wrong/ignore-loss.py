import bisect


def max_equal_level(buckets: list[int], loss: int) -> float:
    # Wrong on purpose: the surplus is counted as if every unit arrived in full.
    b = sorted(buckets)
    n = len(b)
    prefix = [0] * (n + 1)
    for i, x in enumerate(b):
        prefix[i + 1] = prefix[i] + x
    lo, hi = 0.0, float(b[-1])
    for _ in range(100):
        mid = (lo + hi) / 2
        below = bisect.bisect_left(b, mid)
        above = bisect.bisect_right(b, mid)
        deficit = below * mid - prefix[below]
        surplus = (prefix[n] - prefix[above]) - (n - above) * mid
        if surplus >= deficit:
            lo = mid
        else:
            hi = mid
    return lo
