def min_max_subarray_sum(nums: list[int], k: int) -> int:
    n = len(nums)
    total = 0
    for start in range(n):
        low = high = nums[start]
        for end in range(start, min(n, start + k)):
            value = nums[end]
            low = min(low, value)
            high = max(high, value)
            added = high + low
            total += added
    return total
