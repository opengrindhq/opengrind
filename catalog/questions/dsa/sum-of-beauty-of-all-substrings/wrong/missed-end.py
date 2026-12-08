def beauty_sum(s: str) -> int:
    total = 0
    n = len(s)
    for start in range(n):
        counts = [0] * 26
        for end in range(start, n - 1):
            counts[ord(s[end]) - ord("a")] += 1
            present = [c for c in counts if c]
            total += max(present) - min(present)
    return total
