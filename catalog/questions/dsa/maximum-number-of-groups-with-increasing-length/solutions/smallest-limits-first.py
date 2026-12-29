def max_increasing_groups(usage_limits: list[int]) -> int:
    limits = sorted(usage_limits)
    total = 0  # uses seen so far
    groups = 0
    for limit in limits:
        total += limit
        needed = (groups + 1) * (groups + 2) // 2  # uses in groups of 1, 2, ..., groups + 1
        if total >= needed:
            groups += 1  # one number never adds more than one group
    return groups
