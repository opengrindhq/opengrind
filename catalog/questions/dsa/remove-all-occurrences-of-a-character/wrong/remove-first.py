def remove_all_occurrences(s: str, x: str) -> str:
    # Wrong on purpose: removes only the first copy.
    i = s.find(x)
    if i == -1:
        return s
    return s[:i] + s[i + 1:]
