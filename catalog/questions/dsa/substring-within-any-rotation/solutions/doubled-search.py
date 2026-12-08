def substring_in_rotation(s: str, t: str) -> bool:
    return len(t) <= len(s) and t in s + s
