def count_pairs_with_weighted_sum(values, x, y, total):
    # Wrong on purpose: the earlier value is never multiplied by the first coefficient.
    seen = {}
    count = 0
    for v in values:
        count += seen.get(total - v * y, 0)
        seen[v] = seen.get(v, 0) + 1
    return count
