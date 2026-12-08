def insert(intervals: list[list[int]], new_interval: list[int]) -> list[list[int]]:
    # Wrong on purpose: merges the new interval with the first overlap only, then copies the rest unchanged.
    result = []
    start, end = new_interval
    i, n = 0, len(intervals)
    while i < n and intervals[i][1] < start:
        result.append(intervals[i])
        i += 1
    if i < n and intervals[i][0] <= end:
        start = min(start, intervals[i][0])
        end = max(end, intervals[i][1])
        i += 1
    result.append([start, end])
    while i < n:
        result.append(intervals[i])
        i += 1
    return result
