def count_subarrays(nums, min_k, max_k):
    total = 0
    n = len(nums)
    for start in range(n):
        low = high = nums[start]
        for end in range(start, n):
            low = min(low, nums[end])
            high = max(high, nums[end])
            if low == min_k and high == max_k:
                total += 1
    return total
