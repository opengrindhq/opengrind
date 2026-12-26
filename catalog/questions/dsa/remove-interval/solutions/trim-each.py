def remove_interval(intervals: list[list[int]], to_be_removed: list[int]) -> list[list[int]]:
    ra, rb = to_be_removed
    result = []
    for a, b in intervals:
        # Left piece: the interval starts before the removed range starts.
        if a < ra:
            result.append([a, min(b, ra)])
        # Right piece: the interval ends after the removed range ends.
        if rb < b:
            result.append([max(a, rb), b])
    return result
