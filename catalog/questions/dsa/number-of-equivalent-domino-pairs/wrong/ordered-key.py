def num_equiv_domino_pairs(dominoes):
    # Wrong on purpose: the pair is compared as written, so a turned domino never matches.
    counts = {}
    total = 0
    for pair in dominoes:
        key = tuple(pair)
        total += counts.get(key, 0)
        counts[key] = counts.get(key, 0) + 1
    return total
