def minimum_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: only considers adjacent differences (nums[i+1] - nums[i]) even when k > 2.
    if k <= 1:
        return 0
    nums.sort()
    return min(nums[i + 1] - nums[i] for i in range(len(nums) - 1))
