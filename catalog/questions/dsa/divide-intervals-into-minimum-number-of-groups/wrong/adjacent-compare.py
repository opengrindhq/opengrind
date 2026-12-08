def min_groups(intervals: list[list[int]]) -> int:
    sorted_ivs = sorted(intervals, key=lambda x: (x[0], x[1]))
    groups = 1
    last_end = sorted_ivs[0][1]
    for i in range(1, len(sorted_ivs)):
        if sorted_ivs[i][0] <= last_end:
            groups += 1
            last_end = max(last_end, sorted_ivs[i][1])
        else:
            last_end = sorted_ivs[i][1]
    return groups
