def subarrays_with_k_distinct(nums, k):
    total = 0
    for start in range(len(nums)):
        seen = set()
        for end in range(start, len(nums)):
            seen.add(nums[end])
            if len(seen) > k:
                break
            if len(seen) == k:
                total += 1
    return total
