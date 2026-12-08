def longest_ideal_string(s: str, k: int) -> int:
    # best[c] is the longest ideal string seen so far that ends with letter c.
    best = [0] * 26
    for ch in s:
        x = ord(ch) - 97
        lo, hi = max(0, x - k), min(25, x + k)
        extended = 1 + max(best[lo:hi + 1])
        best[x] = max(best[x], extended)
    return max(best)
