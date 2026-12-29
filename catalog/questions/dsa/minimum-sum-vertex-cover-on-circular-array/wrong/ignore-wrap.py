def min_cover_sum(nums: list[int]) -> int:
    # Wrong on purpose: treats the array as a straight line, ignoring the pair of last and first.
    pick, leave = nums[0], 0
    for i in range(1, len(nums)):
        value = nums[i]
        cheaper = min(pick, leave)
        pick, leave = cheaper + value, pick
    return min(pick, leave)
