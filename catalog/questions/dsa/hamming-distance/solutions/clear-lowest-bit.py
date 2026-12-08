def hamming_distance(x, y):
    # The differing positions are the set bits of x ^ y. Clearing the lowest set bit each time counts them.
    diff = x ^ y
    count = 0
    while diff:
        diff &= diff - 1
        count += 1
    return count
