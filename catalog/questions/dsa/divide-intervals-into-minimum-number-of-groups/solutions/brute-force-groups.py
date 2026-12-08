def min_groups(intervals: list[list[int]]) -> int:
    sorted_ivs = sorted(intervals, key=lambda x: x[0])
    groups = []
    for start, end in sorted_ivs:
        placed = False
        for i in range(len(groups)):
            if groups[i] < start:
                groups[i] = end
                placed = True
                break
        if not placed:
            groups.append(end)
    return len(groups)
