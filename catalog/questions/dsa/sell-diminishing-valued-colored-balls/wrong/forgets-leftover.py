import bisect


def max_profit(inventory, orders):
    # Wrong on purpose: sells the balls priced above the cut-off, and forgets the sales left at the cut-off price.
    values = sorted(inventory)
    m = len(values)
    suffix = [0] * (m + 1)
    for i in range(m - 1, -1, -1):
        suffix[i] = suffix[i + 1] + values[i]

    def balls_above(t):
        i = bisect.bisect_right(values, t)
        return suffix[i] - t * (m - i)

    lo, hi = 0, values[-1]
    while lo < hi:
        mid = (lo + hi) // 2
        if balls_above(mid) <= orders:
            hi = mid
        else:
            lo = mid + 1
    threshold = lo

    total = 0
    for v in values:
        if v > threshold:
            total += (v + threshold + 1) * (v - threshold) // 2
    return total % (10 ** 9 + 7)
