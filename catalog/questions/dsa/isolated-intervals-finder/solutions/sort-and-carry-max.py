def find_isolated(intervals: list[list[int]]) -> list[list[int]]:
    order = sorted(intervals)
    n = len(order)
    result = []
    largest_end = -1
    for i, (start, end) in enumerate(order):
        hits_earlier = largest_end >= start
        hits_later = i + 1 < n and order[i + 1][0] <= end
        if not hits_earlier and not hits_later:
            result.append([start, end])
        largest_end = max(largest_end, end)
    return result
