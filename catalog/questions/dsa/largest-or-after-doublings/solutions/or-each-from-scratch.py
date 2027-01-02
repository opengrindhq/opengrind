def maximum_or(nums: list[int], k: int) -> int:
    best = 0
    for i in range(len(nums)):
        others = 0
        for j, value in enumerate(nums):
            if j != i:
                others |= value
        doubled = nums[i] << k
        candidate = others | doubled
        best = max(best, candidate)
    return best
