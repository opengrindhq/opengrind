def min_capping_operations(values: list[int], limit: int) -> int:
    # Wrong on purpose: the cap must be one of the values already in the list.
    a = sorted(values)
    if a[0] == a[-1]:
        return 0
    present = sorted(set(a), reverse=True)

    def total(x):
        return sum(min(v, x) for v in a)

    cap, ops = a[-1], 0
    while cap > a[0]:
        options = [x for x in present if x < cap and total(cap) - total(x) <= limit]
        if not options:
            return -1
        cap = min(options)
        ops += 1
    return ops
