def longest_consecutive(nums: list[int]) -> int:
    present = set(nums)  # every value, once
    best = 0
    for value in present:
        before = value - 1
        starts = before not in present  # nothing just below: a run starts at value
        if not starts:
            continue
        length = 1
        after = value + 1
        while after in present:
            length += 1
            after += 1
        best = max(best, length)
    return best
