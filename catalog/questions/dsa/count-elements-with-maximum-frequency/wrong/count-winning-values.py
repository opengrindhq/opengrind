def max_frequency_elements(nums: list[int]) -> int:
    # Wrong on purpose: counts the tied values instead of adding up their occurrences.
    tally = {}
    for x in nums:
        tally[x] = tally.get(x, 0) + 1
    top = max(tally.values())
    return sum(1 for c in tally.values() if c == top)
