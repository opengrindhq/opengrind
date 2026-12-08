def count_gcd_pairs(low: int, high: int, g: int) -> int:
    # Wrong on purpose: counts every pair of multiples of g, even when their gcd is a bigger multiple of g.
    lo = (low + g - 1) // g
    hi = high // g
    count = max(0, hi - lo + 1)
    return count * count
