from collections import Counter


def maximum_total_damage(power):
    group_total = Counter()
    for p in power:
        group_total[p] += p
    values = sorted(group_total)
    best = [0] * len(values)  # best[i]: best total using only the damages up to values[i]
    for i, v in enumerate(values):
        limit = v - 3  # an earlier damage up to here fits with v
        earlier = 0
        for j in range(i):
            if values[j] <= limit:
                earlier = max(earlier, best[j])
        group = group_total[v]
        cast = earlier + group
        skip = best[i - 1] if i else 0
        best[i] = max(skip, cast)
    return best[-1]
