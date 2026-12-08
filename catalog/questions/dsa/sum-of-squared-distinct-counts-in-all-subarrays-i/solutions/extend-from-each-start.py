def sum_counts(nums: list[int]) -> int:
    total = 0
    for start in range(len(nums)):
        seen = set()
        for end in range(start, len(nums)):
            seen.add(nums[end])
            total += len(seen) ** 2
    return total
