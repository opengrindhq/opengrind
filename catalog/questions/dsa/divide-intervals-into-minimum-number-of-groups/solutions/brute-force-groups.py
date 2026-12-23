def min_groups(intervals: list[list[int]]) -> int:
    sorted_ivs = sorted(intervals, key=lambda x: x[0])
    groups = []  # for each group, the end of its latest interval
    for start, end in sorted_ivs:
        placed = False
        for i in range(len(groups)):
            last_end = groups[i]
            if last_end < start:
                groups[i] = end
                placed = True
                break
        if not placed:
            groups.append(end)  # every group covers start: open a new one
    return len(groups)
