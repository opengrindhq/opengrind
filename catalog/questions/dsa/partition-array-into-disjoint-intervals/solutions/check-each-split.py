def partition_disjoint(nums: list[int]) -> int:
    n = len(nums)
    # Try each left length in turn, and measure the left and right parts from scratch.
    for k in range(1, n):
        left_max = max(nums[j] for j in range(k))
        right_min = min(nums[j] for j in range(k, n))
        if left_max <= right_min:
            return k
    return n
