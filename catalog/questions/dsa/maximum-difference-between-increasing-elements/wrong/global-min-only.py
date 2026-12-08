def maximum_difference(nums: list[int]) -> int:
    # Wrong: only computes difference from the global minimum
    min_idx = nums.index(min(nums))
    if min_idx == len(nums) - 1:
        return -1
    after = max(nums[min_idx + 1:])
    return after - nums[min_idx] if after > nums[min_idx] else -1
