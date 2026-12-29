def count_pairs(coordinates, k):
    counts = {}
    total = 0
    for x, y in coordinates:
        for a in range(k + 1):
            # The x part of the distance is a, so the y part is b. Only one spot is that far away.
            b = k - a
            partner_x = x ^ a
            partner_y = y ^ b
            found = counts.get((partner_x << 20) | partner_y, 0)
            total += found
        # Every coordinate fits in 20 bits, so x and y pack into one key. Record the point after its lookups.
        key = (x << 20) | y
        counts[key] = counts.get(key, 0) + 1
    return total
