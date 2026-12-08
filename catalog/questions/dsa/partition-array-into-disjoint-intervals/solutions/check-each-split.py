def partition_disjoint(nums: list[int]) -> int:
    # Try each left length in turn, and measure the left and right parts from scratch.
    for k in range(1, len(nums)):
        if max(nums[:k]) <= min(nums[k:]):
            return k
    return len(nums)
