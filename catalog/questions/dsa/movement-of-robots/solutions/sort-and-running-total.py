def sum_distance(nums, s, d):
    ends = sorted(x + d if c == "R" else x - d for x, c in zip(nums, s))
    total = 0
    prefix = 0  # the sum of the earlier ends
    for i, p in enumerate(ends):
        # The distance from p to every earlier end, all at once.
        block = p * i
        added = block - prefix
        total += added
        prefix += p
    return total % (10**9 + 7)
