def count_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: subtracts 5, so the last group is never counted.
    return max(0, len(nums) - 5)
