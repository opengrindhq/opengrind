def max_frequency_elements(nums: list[int]) -> int:
    counts = [sum(1 for x in nums if x == v) for v in nums]
    top = max(counts)
    return sum(1 for c in counts if c == top)
