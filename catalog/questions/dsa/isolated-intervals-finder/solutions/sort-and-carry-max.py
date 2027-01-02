def find_isolated(intervals: list[list[int]]) -> list[list[int]]:
    order = sorted(intervals)
    n = len(order)
    result = []
    largest_end = -1
    for i, (start, end) in enumerate(order):
        # After the last interval nothing starts, so use a point just past its end.
        next_start = order[i + 1][0] if i + 1 < n else end + 1
        hits_earlier = largest_end >= start
        hits_later = next_start <= end
        if not hits_earlier and not hits_later:
            result.append([start, end])
        largest_end = max(largest_end, end)
    return result
