def substring_in_rotation(s: str, t: str) -> bool:
    # Wrong on purpose: no length check, so a long t can cross the join.
    return t in s + s
