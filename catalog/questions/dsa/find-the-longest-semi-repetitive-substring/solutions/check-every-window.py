def longest_semi_repetitive_substring(s: str) -> int:
    n = len(s)
    best = 1
    for start in range(n):
        length = 0  # the longest allowed window from this start
        for end in range(start, n):
            repeats = 0
            for k in range(start + 1, end + 1):
                if s[k] == s[k - 1]:
                    repeats += 1
            if repeats <= 1:
                length = end - start + 1
        best = max(best, length)
    return best
