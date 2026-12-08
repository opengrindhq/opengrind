def number_of_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts pieces with at least k odd values, so pieces with more odd values are counted too.
    count = 0
    for start in range(len(nums)):
        odd = 0
        for end in range(start, len(nums)):
            odd += nums[end] % 2
            if odd >= k:
                count += 1
    return count
