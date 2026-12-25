def first_repeated(s: str) -> str:
    for i in range(len(s)):
        rest = s[i + 1:]
        if s[i] in rest:
            return s[i]
    return '%'
