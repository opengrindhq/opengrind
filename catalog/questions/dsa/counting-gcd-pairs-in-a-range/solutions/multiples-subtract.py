def count_gcd_pairs(low: int, high: int, g: int) -> int:
    lo = (low + g - 1) // g
    hi = high // g
    if lo > hi:
        return 0
    # exact[d] counts the pairs (a, b) in [lo, hi] whose gcd is exactly d.
    exact = [0] * (hi + 1)
    for d in range(hi, 0, -1):
        count = hi // d - (lo - 1) // d
        pairs = count * count
        for k in range(2 * d, hi + 1, d):
            pairs -= exact[k]
        exact[d] = pairs
    return exact[1]
