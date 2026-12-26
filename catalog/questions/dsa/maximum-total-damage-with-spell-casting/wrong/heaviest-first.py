from collections import Counter


def maximum_total_damage(power):
    # Wrong on purpose: takes the largest group total first, so one group can rule out two that earn more.
    group_total = Counter()
    for p in power:
        group_total[p] += p
    blocked = set()
    total = 0
    for v in sorted(group_total, key=lambda v: -group_total[v]):
        group = group_total[v]
        if v in blocked:
            continue
        total += group
        blocked.update((v - 2, v - 1, v, v + 1, v + 2))
    return total
