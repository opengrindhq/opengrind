def max_increasing_groups(usage_limits: list[int]) -> int:
    total = 0
    groups = 0  # the next group must hold groups + 1 different numbers
    for limit in sorted(usage_limits):
        total += limit
        if total >= (groups + 1) * (groups + 2) // 2:
            groups += 1
    return groups
