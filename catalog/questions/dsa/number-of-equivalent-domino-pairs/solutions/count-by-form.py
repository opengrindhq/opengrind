def num_equiv_domino_pairs(dominoes):
    counts = {}
    total = 0
    for a, b in dominoes:
        key = (a, b) if a <= b else (b, a)
        total += counts.get(key, 0)
        counts[key] = counts.get(key, 0) + 1
    return total
