def insert(intervals: list[list[int]], new_interval: list[int]) -> list[list[int]]:
    result = []
    start, end = new_interval
    i, n = 0, len(intervals)
    # Intervals that end before the new one starts stay as they are.
    while i < n and intervals[i][1] < start:
        result.append(intervals[i])
        i += 1
    # Every interval that overlaps or touches the new one is merged into it.
    while i < n and intervals[i][0] <= end:
        current = intervals[i]
        start = min(start, current[0])
        end = max(end, current[1])
        i += 1
    result.append([start, end])
    # The rest start after the merged interval ends, so they are copied unchanged.
    while i < n:
        result.append(intervals[i])
        i += 1
    return result
