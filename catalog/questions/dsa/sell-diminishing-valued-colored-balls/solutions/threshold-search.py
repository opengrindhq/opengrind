import bisect


def max_profit(inventory, orders):
    values = sorted(inventory)
    m = len(values)
    suffix = [0] * (m + 1)  # suffix[i] is the sum of values[i:]
    for i in range(m - 1, -1, -1):
        suffix[i] = suffix[i + 1] + values[i]

    def balls_above(t):
        # Balls priced above t: every ball of the colours with more than t, minus the t cheapest of each.
        i = bisect.bisect_right(values, t)
        whole = suffix[i]
        cheap = t * (m - i)
        over = whole - cheap
        return over

    # The smallest price t with at most `orders` balls priced above it.
    lo, hi = 0, values[-1]
    while lo < hi:
        mid = (lo + hi) // 2
        above = balls_above(mid)
        if above <= orders:
            hi = mid
        else:
            lo = mid + 1
    threshold = lo

    total, sold = 0, 0
    for v in values:
        if v > threshold:
            first = threshold + 1  # this colour sells the prices first through v
            count = v - threshold
            series = (first + v) * count // 2
            total += series
            sold += count
    rest = orders - sold
    total += rest * threshold  # the rest sell at the threshold price
    return total % (10 ** 9 + 7)
