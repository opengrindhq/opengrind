def maximum_groups(grades: list[int]) -> int:
    order = sorted(grades)
    totals = []  # one total for each group built
    first = 0
    size = 1
    while first < len(order):
        group = order[first:first + size]
        total = sum(group)
        if len(group) == size:
            totals.append(total)
        else:
            # Too few students for a bigger group: they join the last one.
            totals[-1] += total
        first += size
        size += 1
    return len(totals)
