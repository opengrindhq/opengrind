def check_if_can_break(s1: str, s2: str) -> bool:
    # Slip: only checks whether the first string can break the second, forgetting the other way round.
    a = sorted(s1)
    b = sorted(s2)
    return all(x >= y for x, y in zip(a, b))
