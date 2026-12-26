def beauty_sum(s: str) -> int:
    total = 0
    n = len(s)
    for start in range(n):
        for end in range(start, n):
            substring = s[start:end + 1]
            counts: dict[str, int] = {}
            for ch in substring:
                counts[ch] = counts.get(ch, 0) + 1
            most, least = max(counts.values()), min(counts.values())
            beauty = most - least
            total += beauty
    return total
