def min_changes(s: str) -> int:
    if len(s) > 26:
        return -1
    return len(s) - len(set(s))
