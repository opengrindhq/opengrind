def count_pairs_with_weighted_sum(values, x, y, total):
    seen = {}
    count = 0
    for value in values:
        needed = total - value * y
        matches = seen.get(needed, 0)
        count += matches
        product = value * x
        seen[product] = seen.get(product, 0) + 1
    return count
