def dominant_index(nums: list[int]) -> int:
    # Wrong on purpose: needs the largest to be more than twice the second largest, not at least twice.
    ordered = sorted(nums)
    largest_index = nums.index(ordered[-1])
    return largest_index if ordered[-1] > 2 * ordered[-2] else -1
