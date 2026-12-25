def count_k_distinct(s: str, k: int) -> int:
    # Wrong on purpose: counts the substrings with at most k different letters and never subtracts.
    counts = {}
    left = 0
    total = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        while len(counts) > k:
            out = s[left]
            counts[out] -= 1
            if counts[out] == 0:
                del counts[out]
            left += 1
        total += right - left + 1
    return total
