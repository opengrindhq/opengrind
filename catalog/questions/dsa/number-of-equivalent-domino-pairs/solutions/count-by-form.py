def num_equiv_domino_pairs(dominoes):
    counts = {}
    total = 0
    for a, b in dominoes:
        small = min(a, b)
        large = max(a, b)
        key = (small, large)
        before = counts.get(key, 0)  # each earlier domino of this form makes one pair with this one
        total += before
        counts[key] = before + 1
    return total
