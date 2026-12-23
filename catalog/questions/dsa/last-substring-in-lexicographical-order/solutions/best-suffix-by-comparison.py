def last_substring(s: str) -> str:
    best = 0
    for i in range(1, len(s)):
        tail, kept = s[i:], s[best:]
        if tail > kept:
            best = i
    return s[best:]
