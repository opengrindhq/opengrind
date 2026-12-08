def find_isolated(intervals: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: only the immediate neighbours in sorted order are checked.
    order = sorted(intervals)
    n = len(order)
    result = []
    for i, (start, end) in enumerate(order):
        hits_before = i > 0 and order[i - 1][1] >= start
        hits_after = i + 1 < n and order[i + 1][0] <= end
        if not hits_before and not hits_after:
            result.append([start, end])
    return result
