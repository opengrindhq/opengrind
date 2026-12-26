def can_split(s: str) -> bool:
    # Wrong on purpose: only three copies of a letter side by side are noticed.
    for i in range(len(s) - 2):
        if s[i] == s[i + 1] == s[i + 2]:
            return True
    return False
