def third_max(nums: list[int]) -> int:
    # Wrong on purpose: sorts the list keeping repeats, then takes the third entry.
    ordered = sorted(nums, reverse=True)
    if len(ordered) < 3:
        return ordered[0]
    return ordered[2]
