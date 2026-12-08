def is_scramble(s1: str, s2: str) -> bool:
    # Wrong on purpose: checks only that the letters match, ignoring the order the cuts would give.
    return sorted(s1) == sorted(s2)
