def first_repeated(s: str) -> str:
    # Wrong on purpose: only looks for a letter doubled right next to itself.
    for i in range(len(s) - 1):
        if s[i] == s[i + 1]:
            return s[i]
    return '%'
