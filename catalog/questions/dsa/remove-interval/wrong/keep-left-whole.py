def remove_interval(intervals: list[list[int]], to_be_removed: list[int]) -> list[list[int]]:
    # Wrong on purpose: an interval that starts before the removed range keeps its full length.
    ra, rb = to_be_removed
    result = []
    for a, b in intervals:
        if a < ra:
            result.append([a, b])
        elif rb < b:
            result.append([max(a, rb), b])
    return result
