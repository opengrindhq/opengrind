from collections import Counter


def maximum_total_damage(power):
    group_total = Counter()  # equal damages never clash, so they are cast together
    for p in power:
        group_total[p] += p
    values = sorted(group_total)
    best = 0
    for mask in range(1 << len(values)):
        chosen = [values[i] for i in range(len(values)) if mask >> i & 1]
        total = sum(group_total[v] for v in chosen)
        # Two chosen damages one or two apart clash.
        if all(b - a >= 3 for a, b in zip(chosen, chosen[1:])):
            best = max(best, total)
    return best
