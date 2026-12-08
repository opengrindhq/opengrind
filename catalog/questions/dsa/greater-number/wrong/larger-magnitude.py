def greater_number(a: int, b: int) -> int:
    # Wrong on purpose: keeps the number farther from zero.
    return a if abs(a) > abs(b) else b
