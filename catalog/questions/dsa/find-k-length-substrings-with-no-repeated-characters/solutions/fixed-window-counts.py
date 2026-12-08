def count_distinct_k_substrings(s: str, k: int) -> int:
    counts: dict[str, int] = {}
    total = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        if right >= k:
            out = s[right - k]
            counts[out] -= 1
            if counts[out] == 0:
                del counts[out]
        if right >= k - 1 and len(counts) == k:
            total += 1
    return total
