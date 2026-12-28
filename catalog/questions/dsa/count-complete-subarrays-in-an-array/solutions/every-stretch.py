def count_complete_subarrays(nums: list[int]) -> int:
    need = len(set(nums))
    total = 0
    for start in range(len(nums)):
        seen = set()  # the different values in nums[start..end]
        found = 0
        for end in range(start, len(nums)):
            seen.add(nums[end])
            if len(seen) == need:
                found += 1
        total += found
    return total
