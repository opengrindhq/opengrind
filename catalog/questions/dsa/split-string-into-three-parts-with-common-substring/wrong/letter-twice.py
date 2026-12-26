def can_split(s: str) -> bool:
    # Wrong on purpose: two copies of a letter are treated as enough.
    return len(set(s)) < len(s)
