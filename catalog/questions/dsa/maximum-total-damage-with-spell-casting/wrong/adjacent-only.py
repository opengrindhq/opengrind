from bisect import bisect_right
from collections import Counter


def maximum_total_damage(power):
    # Wrong on purpose: only damages one step apart are treated as clashing.
    weight = Counter()
    for p in power:
        weight[p] += p
    values = sorted(weight)
    best = [0] * (len(values) + 1)
    for i, v in enumerate(values, 1):
        j = bisect_right(values, v - 2, 0, i - 1)
        best[i] = max(best[i - 1], best[j] + weight[v])
    return best[-1]
