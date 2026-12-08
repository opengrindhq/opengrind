def max_partition_value(nums: list[int], k: int) -> int:
    # Wrong on purpose: the smallest and largest come from the whole array, once, not from each part.
    return sum(nums) - min(nums) + max(nums)
