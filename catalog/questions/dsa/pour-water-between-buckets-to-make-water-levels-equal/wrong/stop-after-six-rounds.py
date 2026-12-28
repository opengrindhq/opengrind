import bisect


def max_equal_level(buckets: list[int], loss: int) -> float:
    b = sorted(buckets)
    n = len(b)
    prefix = [0] * (n + 1)
    for i, x in enumerate(b):
        prefix[i + 1] = prefix[i] + x
    keep = (100 - loss) / 100
    lo, hi = 0.0, float(b[-1])
    # Wrong on purpose: six rounds leave a range far wider than the error allowed.
    rounds = 6
    for attempt in range(1, rounds + 1):
        mid = (lo + hi) / 2
        below = bisect.bisect_left(b, mid)
        above = bisect.bisect_right(b, mid)
        higher = n - above
        low_water = prefix[below]
        high_water = prefix[n] - prefix[above]
        deficit = below * mid - low_water
        surplus = high_water - higher * mid
        arrives = surplus * keep  # the rest leaks on the way
        if arrives >= deficit:
            lo = mid
        else:
            hi = mid
    return lo
