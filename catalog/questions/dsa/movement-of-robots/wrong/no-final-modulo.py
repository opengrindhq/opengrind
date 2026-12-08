def sum_distance(nums, s, d):
    final = sorted(x + d if c == "R" else x - d for x, c in zip(nums, s))
    total = 0
    prefix = 0
    for i, p in enumerate(final):
        total += p * i - prefix
        prefix += p
    # The modulo is left out.
    return total
