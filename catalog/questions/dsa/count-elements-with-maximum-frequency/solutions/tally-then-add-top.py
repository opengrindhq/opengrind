def max_frequency_elements(nums: list[int]) -> int:
    tally = {}
    for x in nums:
        c = tally.get(x, 0) + 1
        tally[x] = c
    top = max(tally.values())
    total = 0
    for c in tally.values():
        if c == top:
            total += c
    return total
