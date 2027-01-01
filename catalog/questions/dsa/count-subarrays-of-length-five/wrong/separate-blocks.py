def count_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: cuts the list into blocks, so overlapping groups are missed.
    return len(nums) // 5
