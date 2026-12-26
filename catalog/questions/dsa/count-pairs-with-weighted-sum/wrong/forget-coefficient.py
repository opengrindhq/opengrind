def count_pairs_with_weighted_sum(values, x, y, total):
    # Wrong on purpose: the earlier value is recorded as it is, never multiplied by x.
    seen = {}
    count = 0
    for value in values:
        needed = total - value * y
        matches = seen.get(needed, 0)
        count += matches
        seen[value] = seen.get(value, 0) + 1
    return count
