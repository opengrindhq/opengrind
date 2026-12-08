def max_frequency_elements(nums: list[int]) -> int:
    tally = {}
    for x in nums:
        tally[x] = tally.get(x, 0) + 1
    top = max(tally.values())
    return sum(c for c in tally.values() if c == top)
