def remove_covered_intervals(intervals: list[list[int]]) -> int:
    kept = 0
    for i in range(len(intervals)):
        start, end = intervals[i]
        cover = -1  # the position of the first interval found that covers this one
        for j in range(len(intervals)):
            if j != i and intervals[j][0] <= start and end <= intervals[j][1]:
                cover = j
                break
        if cover == -1:
            kept += 1
    return kept
