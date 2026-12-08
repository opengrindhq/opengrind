def subarrays_with_k_distinct(nums, k):
    # Wrong on purpose: adds one per right end, though several left ends may give exactly k values.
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
        if len(counts) == k:
            total += 1
    return total
