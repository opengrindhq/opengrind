def longest_exact_distinct(s: str, k: int) -> int:
    # Wrong on purpose: the longest window with at most k different letters, whatever its exact count.
    counts = {}
    left = 0
    best = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        while len(counts) > k:
            out = s[left]
            counts[out] -= 1
            if counts[out] == 0:
                del counts[out]
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
