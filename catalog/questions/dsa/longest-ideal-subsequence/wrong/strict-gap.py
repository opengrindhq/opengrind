def longest_ideal_string(s: str, k: int) -> int:
    # Wrong on purpose: the gap must be strictly less than k, so a gap of exactly k is refused.
    best = [0] * 26
    for ch in s:
        x = ord(ch) - 97
        lo, hi = max(0, x - k + 1), min(25, x + k - 1)
        extended = 1 + max(best[lo:hi + 1]) if lo <= hi else 1
        best[x] = max(best[x], extended)
    return max(best)
