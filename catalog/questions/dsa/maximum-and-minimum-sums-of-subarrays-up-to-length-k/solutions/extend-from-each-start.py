def min_max_subarray_sum(nums: list[int], k: int) -> int:
    n = len(nums)
    total = 0
    for start in range(n):
        lo = hi = nums[start]
        for end in range(start, min(n, start + k)):
            lo = min(lo, nums[end])
            hi = max(hi, nums[end])
            total += lo + hi
    return total
