def longest_prefix(s: str) -> str:
    n = len(s)
    for k in range(n - 1, 0, -1):
        # Compare the prefix of length k with the suffix of length k, one letter at a time.
        if all(s[i] == s[n - k + i] for i in range(k)):
            return s[:k]
    return ""
