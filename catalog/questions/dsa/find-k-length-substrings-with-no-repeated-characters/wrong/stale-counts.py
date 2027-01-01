def count_distinct_k_substrings(s: str, k: int) -> int:
    # Wrong on purpose: the letter that leaves the window is never removed from the counts.
    counts: dict[str, int] = {}
    total = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        window = s[max(0, right - k + 1):right + 1]
        if len(window) == k and len(counts) == k:
            total += 1
    return total
