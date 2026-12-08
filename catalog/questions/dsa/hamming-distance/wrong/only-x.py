def hamming_distance(x, y):
    # Wrong on purpose: counts the set bits of x alone and ignores y.
    return bin(x).count("1")
