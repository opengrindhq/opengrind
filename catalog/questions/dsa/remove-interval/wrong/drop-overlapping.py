def remove_interval(intervals: list[list[int]], to_be_removed: list[int]) -> list[list[int]]:
    # Wrong on purpose: drops every interval that overlaps the removed range, instead of cutting it.
    ra, rb = to_be_removed
    result = []
    for a, b in intervals:
        if b <= ra or a >= rb:
            result.append([a, b])
    return result
