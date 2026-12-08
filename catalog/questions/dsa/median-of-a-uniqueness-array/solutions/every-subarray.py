def median_of_uniqueness_array(nums: list[int]) -> int:
    counts = []
    n = len(nums)
    for start in range(n):
        seen = set()
        for end in range(start, n):
            seen.add(nums[end])
            counts.append(len(seen))
    counts.sort()
    return counts[(len(counts) - 1) // 2]
