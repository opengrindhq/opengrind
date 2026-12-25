def remove_occurrences(s: str, part: str) -> str:
    while part in s:
        i = s.find(part)
        end = i + len(part)
        s = s[:i] + s[end:]
    return s
