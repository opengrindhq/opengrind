def longest_prefix(s: str) -> str:
    # Wrong on purpose: accepts a prefix that appears anywhere after its first letter.
    for k in range(len(s) - 1, 0, -1):
        if s[:k] in s[1:]:
            return s[:k]
    return ""
