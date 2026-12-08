def longest_semi_repetitive_substring(s: str) -> int:
    n = len(s)
    best = 1
    for start in range(n):
        for end in range(start, n):
            repeats = sum(1 for k in range(start + 1, end + 1) if s[k] == s[k - 1])
            if repeats <= 1:
                best = max(best, end - start + 1)
    return best
