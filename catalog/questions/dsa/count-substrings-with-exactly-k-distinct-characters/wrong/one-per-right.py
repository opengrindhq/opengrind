def count_k_distinct(s: str, k: int) -> int:
    # Wrong on purpose: counts one substring per end position, the one starting at the leftmost valid start.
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
        if len(counts) == k:
            total += 1
    return total
