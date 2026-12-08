def sum_distance(nums, s, d):
    final = sorted(x + d if c == "R" else x - d for x, c in zip(nums, s))
    total = 0
    prefix = 0
    for i, p in enumerate(final):
        # Distance from p to each earlier position, all added at once.
        total += p * i - prefix
        prefix += p
    return total % (10**9 + 7)
