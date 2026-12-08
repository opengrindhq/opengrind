def min_repeats(s: str, n: int) -> int:
    # Wrong on purpose: each letter's count is rounded down instead of up.
    freq = [0] * 26
    for ch in s:
        freq[ord(ch) - ord('a')] += 1
    counts = [c for c in freq if c > 0]
    lo, hi = 1, max(counts)
    while lo < hi:
        mid = (lo + hi) // 2
        length = sum(c // mid for c in counts)
        if length <= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
