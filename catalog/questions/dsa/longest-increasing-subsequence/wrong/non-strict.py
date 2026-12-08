def length_of_lis(nums: list[int]) -> int:
    # Wrong on purpose: equal values count as rising.
    best = [1] * len(nums)
    for i in range(len(nums)):
        for j in range(i):
            if nums[j] <= nums[i]:
                best[i] = max(best[i], best[j] + 1)
    return max(best)
