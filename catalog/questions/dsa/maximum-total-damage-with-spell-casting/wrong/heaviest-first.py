from collections import Counter


def maximum_total_damage(power):
    # Wrong on purpose: greedy on total damage, so one heavy damage can rule out two better picks.
    weight = Counter()
    for p in power:
        weight[p] += p
    blocked = set()
    total = 0
    for v in sorted(weight, key=lambda v: -weight[v]):
        if v in blocked:
            continue
        total += weight[v]
        blocked.update((v - 2, v - 1, v, v + 1, v + 2))
    return total
