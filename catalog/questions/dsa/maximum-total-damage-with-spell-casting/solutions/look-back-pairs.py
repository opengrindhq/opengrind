from collections import Counter


def maximum_total_damage(power):
    weight = Counter()
    for p in power:
        weight[p] += p
    values = sorted(weight)
    best = [0] * len(values)  # best[i]: best total using only the damages up to values[i]
    for i, v in enumerate(values):
        # The best total from earlier damages that can still go with v.
        earlier = 0
        for j in range(i):
            if values[j] <= v - 3:
                earlier = max(earlier, best[j])
        best[i] = max(best[i - 1] if i else 0, earlier + weight[v])
    return best[-1]
