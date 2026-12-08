def minimum_difference(nums: list[int], k: int) -> int:
    if k <= 1:
        return 0
    nums.sort()
    best = nums[k - 1] - nums[0]
    for i in range(1, len(nums) - k + 1):
        diff = nums[i + k - 1] - nums[i]
        if diff < best:
            best = diff
    return best
