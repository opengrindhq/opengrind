from collections import Counter


def maximum_total_damage(power):
    weight = Counter()
    for p in power:
        weight[p] += p
    values = sorted(weight)
    best = 0
    for mask in range(1 << len(values)):
        chosen = [values[i] for i in range(len(values)) if mask >> i & 1]
        if all(b - a >= 3 for a, b in zip(chosen, chosen[1:])):
            best = max(best, sum(weight[v] for v in chosen))
    return best
