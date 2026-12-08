def last_substring(s: str) -> str:
    best = 0
    for i in range(1, len(s)):
        if s[i:] > s[best:]:
            best = i
    return s[best:]
