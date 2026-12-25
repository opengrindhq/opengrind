def max_frequency_elements(nums: list[int]) -> int:
    # Wrong on purpose: adds 1 for each value with the top count, not all of its copies.
    tally = {}
    for x in nums:
        tally[x] = tally.get(x, 0) + 1
    top = max(tally.values())
    return sum(1 for c in tally.values() if c == top)
