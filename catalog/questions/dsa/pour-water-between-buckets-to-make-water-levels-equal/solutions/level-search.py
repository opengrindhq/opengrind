import bisect


def max_equal_level(buckets: list[int], loss: int) -> float:
    b = sorted(buckets)
    n = len(b)
    prefix = [0] * (n + 1)
    for i, x in enumerate(b):
        prefix[i + 1] = prefix[i] + x
    keep = (100 - loss) / 100
    lo, hi = 0.0, float(b[-1])
    for _ in range(100):
        mid = (lo + hi) / 2
        below = bisect.bisect_left(b, mid)
        above = bisect.bisect_right(b, mid)
        deficit = below * mid - prefix[below]
        surplus = (prefix[n] - prefix[above]) - (n - above) * mid
        if surplus * keep >= deficit:
            lo = mid
        else:
            hi = mid
    return lo
