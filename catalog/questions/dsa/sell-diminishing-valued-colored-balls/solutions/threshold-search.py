import bisect


def max_profit(inventory, orders):
    values = sorted(inventory)
    m = len(values)
    suffix = [0] * (m + 1)  # suffix[i] is the sum of values[i:]
    for i in range(m - 1, -1, -1):
        suffix[i] = suffix[i + 1] + values[i]

    def balls_above(t):
        # Balls priced above t: each colour with more than t balls contributes its count above t.
        i = bisect.bisect_right(values, t)
        return suffix[i] - t * (m - i)

    # The smallest price t with at most `orders` balls priced above it.
    lo, hi = 0, values[-1]
    while lo < hi:
        mid = (lo + hi) // 2
        if balls_above(mid) <= orders:
            hi = mid
        else:
            lo = mid + 1
    threshold = lo

    total, sold = 0, 0
    for v in values:
        if v > threshold:
            count = v - threshold  # prices threshold + 1 through v
            total += (v + threshold + 1) * count // 2
            sold += count
    total += (orders - sold) * threshold  # the rest sell at the threshold price
    return total % (10 ** 9 + 7)
