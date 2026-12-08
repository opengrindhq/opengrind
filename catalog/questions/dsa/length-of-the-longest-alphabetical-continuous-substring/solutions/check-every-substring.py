def longest_continuous_substring(s: str) -> int:
    best = 0
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            part = s[i:j]
            if all(ord(b) - ord(a) == 1 for a, b in zip(part, part[1:])):
                best = max(best, len(part))
    return best
