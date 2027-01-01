def longest_continuous_substring(s: str) -> int:
    best = 0
    n = len(s)
    for start in range(n):
        longest = 0  # the longest alphabetical substring that begins at start
        for end in range(start, n):
            part = s[start:end + 1]
            if all(ord(b) - ord(a) == 1 for a, b in zip(part, part[1:])):
                longest = len(part)
        best = max(best, longest)
    return best
