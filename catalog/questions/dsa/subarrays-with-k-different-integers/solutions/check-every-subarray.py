def subarrays_with_k_distinct(nums, k):
    total = 0
    for start in range(len(nums)):
        seen = set()
        found = 0  # subarrays from this start with exactly k different values
        for end in range(start, len(nums)):
            seen.add(nums[end])
            if len(seen) > k:
                break  # every longer one holds these values too
            if len(seen) == k:
                found += 1
        total += found
    return total
