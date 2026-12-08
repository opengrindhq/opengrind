def min_sum_after_halving(nums: list[int], k: int) -> int:
    # Wrong on purpose: halve the k largest once each, after a single sort.
    nums = sorted(nums, reverse=True)
    for i in range(min(k, len(nums))):
        nums[i] //= 2
    return sum(nums)
