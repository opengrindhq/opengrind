def longest_ideal_string(s: str, k: int) -> int:
    # best[c] is the longest ideal string seen so far that ends with letter c.
    best = [0] * 26
    for ch in s:
        x = ord(ch) - 97
        lo, hi = max(0, x - k), min(25, x + k)
        longest = max(best[lo:hi + 1])  # the longest string this letter can follow
        best[x] = max(best[x], longest + 1)
    return max(best)
