def third_max(nums: list[int]) -> int:
    # Wrong on purpose: with fewer than three distinct values, returns the smallest instead of the largest.
    distinct = sorted(set(nums), reverse=True)
    if len(distinct) < 3:
        return distinct[-1]
    return distinct[2]
