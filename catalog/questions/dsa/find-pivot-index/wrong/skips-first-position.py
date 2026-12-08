def pivot_index(nums: list[int]) -> int:
    # Wrong on purpose: the first position is assumed never to balance.
    total = sum(nums)
    left = nums[0]
    for i in range(1, len(nums)):
        if left == total - left - nums[i]:
            return i
        left += nums[i]
    return -1
