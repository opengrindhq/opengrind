def dominant_index(nums: list[int]) -> int:
    ordered = sorted(nums)
    if ordered[-1] < 2 * ordered[-2]:
        return -1
    return nums.index(ordered[-1])
