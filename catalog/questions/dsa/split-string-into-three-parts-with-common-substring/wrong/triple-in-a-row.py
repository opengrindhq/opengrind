def can_split(s: str) -> bool:
    # Wrong on purpose: only three copies of a letter in a row are counted.
    return any(s[i] == s[i + 1] == s[i + 2] for i in range(len(s) - 2))
