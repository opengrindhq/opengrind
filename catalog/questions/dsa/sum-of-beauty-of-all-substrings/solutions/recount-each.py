def beauty_sum(s: str) -> int:
    total = 0
    n = len(s)
    for start in range(n):
        for end in range(start, n):
            counts: dict[str, int] = {}
            for ch in s[start:end + 1]:
                counts[ch] = counts.get(ch, 0) + 1
            total += max(counts.values()) - min(counts.values())
    return total
