def count_pairs_with_weighted_sum(values, x, y, total):
    seen = {}
    count = 0
    for v in values:
        count += seen.get(total - v * y, 0)
        key = v * x
        seen[key] = seen.get(key, 0) + 1
    return count
