def max_frequency_elements(nums: list[int]) -> int:
    counts = []
    for v in nums:
        # Scan the whole list again to count the copies of v.
        counts.append(sum(1 for x in nums if x == v))
    top = max(counts)
    return sum(1 for c in counts if c == top)
