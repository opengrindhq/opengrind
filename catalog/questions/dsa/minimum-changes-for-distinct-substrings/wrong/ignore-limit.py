def min_changes(s: str) -> int:
    # Wrong on purpose: forgets that only 26 letters exist.
    return len(s) - len(set(s))
