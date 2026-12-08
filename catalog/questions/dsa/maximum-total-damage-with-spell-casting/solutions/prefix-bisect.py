from bisect import bisect_right
from collections import Counter


def maximum_total_damage(power):
    weight = Counter()
    for p in power:
        weight[p] += p
    values = sorted(weight)
    best = [0] * (len(values) + 1)  # best[i]: best total using only the first i distinct damages
    for i, v in enumerate(values, 1):
        # Only damages at most v - 3 can be cast together with v.
        j = bisect_right(values, v - 3, 0, i - 1)
        best[i] = max(best[i - 1], best[j] + weight[v])
    return best[-1]
