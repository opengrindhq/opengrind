from bisect import bisect_right
from collections import Counter


def maximum_total_damage(power):
    # Wrong on purpose: only damages one apart are treated as clashing.
    group_total = Counter()
    for p in power:
        group_total[p] += p
    values = sorted(group_total)
    best = [0] * (len(values) + 1)
    for i, v in enumerate(values, 1):
        limit = v - 2
        j = bisect_right(values, limit, 0, i - 1)
        group = group_total[v]
        cast = best[j] + group
        skip = best[i - 1]
        best[i] = max(skip, cast)
    return best[-1]
