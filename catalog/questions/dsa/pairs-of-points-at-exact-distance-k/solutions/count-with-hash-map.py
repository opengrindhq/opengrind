def count_pairs(coordinates, k):
    counts = {}
    total = 0
    for x, y in coordinates:
        for a in range(k + 1):
            # The XOR parts of the distance are a and k - a, so the partner sits at (x ^ a, y ^ (k - a)).
            total += counts.get(((x ^ a) << 20) | (y ^ (k - a)), 0)
        # Both coordinates are at most 10^6, so each fits in 20 bits and a point packs into one key.
        key = (x << 20) | y
        counts[key] = counts.get(key, 0) + 1
    return total
