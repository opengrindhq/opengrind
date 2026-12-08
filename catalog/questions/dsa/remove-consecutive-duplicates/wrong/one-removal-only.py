def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: drop the first repeated letter, then return without checking the rest.
    for i in range(1, len(s)):
        if s[i] == s[i - 1]:
            return s[:i] + s[i + 1:]
    return s
