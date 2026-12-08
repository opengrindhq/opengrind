def hamming_distance(x, y):
    # Wrong on purpose: checks only the 30 lowest bit positions.
    diff = x ^ y
    return sum((diff >> i) & 1 for i in range(30))
