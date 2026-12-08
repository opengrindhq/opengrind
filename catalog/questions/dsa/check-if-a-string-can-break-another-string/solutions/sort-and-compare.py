def check_if_can_break(s1: str, s2: str) -> bool:
    a = sorted(s1)
    b = sorted(s2)
    first_breaks = all(x >= y for x, y in zip(a, b))
    second_breaks = all(y >= x for x, y in zip(a, b))
    return first_breaks or second_breaks
