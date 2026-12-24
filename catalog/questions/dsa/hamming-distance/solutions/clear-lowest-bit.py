def hamming_distance(x, y):
    # x ^ y has a 1 exactly where the two numbers differ. Each pass clears its lowest 1, so the passes count them.
    diff = x ^ y
    remaining = diff
    count = 0
    while remaining:
        count += 1
        below = remaining - 1
        rest = remaining & below
        remaining = rest
    return count
