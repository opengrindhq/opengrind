def min_repeats(s: str, n: int) -> int:
    freq = [0] * 26
    for ch in s:
        freq[ord(ch) - ord('a')] += 1
    counts = [c for c in freq if c > 0]
    lo, hi = 1, max(counts)
    while lo < hi:
        mid = (lo + hi) // 2
        # With mid equal copies, one copy needs each letter's count divided by mid, rounded up.
        shares = [(c + mid - 1) // mid for c in counts]
        length = sum(shares)
        if length <= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
