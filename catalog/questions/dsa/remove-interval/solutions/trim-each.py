def remove_interval(intervals: list[list[int]], to_be_removed: list[int]) -> list[list[int]]:
    ra, rb = to_be_removed
    result = []
    for a, b in intervals:
        # A piece left of the removed range, if the interval starts before it.
        if a < ra:
            result.append([a, min(b, ra)])
        # A piece right of the removed range, if the interval ends after it.
        if rb < b:
            result.append([max(a, rb), b])
    return result
