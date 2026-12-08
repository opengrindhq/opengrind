def repeated_character(s: str) -> str:
    for i in range(len(s)):
        for j in range(i):
            if s[i] == s[j]:
                return s[i]
    return ""
