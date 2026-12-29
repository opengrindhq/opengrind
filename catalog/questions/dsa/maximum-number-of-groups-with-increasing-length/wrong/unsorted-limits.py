def max_increasing_groups(usage_limits: list[int]) -> int:
    # Wrong on purpose: the limits are read in the order they were given, not from smallest to largest.
    total = 0
    groups = 0
    for limit in usage_limits:
        total += limit
        needed = (groups + 1) * (groups + 2) // 2
        if total >= needed:
            groups += 1
    return groups
