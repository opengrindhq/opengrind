def subarrays_with_k_distinct(nums, k):
    # Wrong on purpose: counts subarrays with at most k values and never subtracts the smaller count.
    counts = {}
    left = 0
    total = 0
    for right, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        while len(counts) > k:
            counts[nums[left]] -= 1
            if counts[nums[left]] == 0:
                del counts[nums[left]]
            left += 1
        total += right - left + 1
    return total
