def is_scramble(s1: str, s2: str) -> bool:
    # Wrong on purpose: every cut is tried, but the two pieces are only ever kept in their original order.
    if s1 == s2:
        return True
    if sorted(s1) != sorted(s2):
        return False
    for cut in range(1, len(s1)):
        if is_scramble(s1[:cut], s2[:cut]) and is_scramble(s1[cut:], s2[cut:]):
            return True
    return False
