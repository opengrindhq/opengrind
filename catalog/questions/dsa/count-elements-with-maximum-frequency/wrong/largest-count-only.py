def max_frequency_elements(nums: list[int]) -> int:
    # Wrong on purpose: returns only the top count, and forgets the other values that reach it.
    tally = {}
    for x in nums:
        tally[x] = tally.get(x, 0) + 1
    return max(tally.values())
