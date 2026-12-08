def max_differing_positions(s: str) -> int:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    top = max(counts.values())
    n = len(s)
    return n - max(0, 2 * top - n)
