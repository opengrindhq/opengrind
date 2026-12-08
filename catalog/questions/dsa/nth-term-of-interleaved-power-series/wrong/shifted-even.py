def nth_term(n: int) -> int:
    # Wrong on purpose: even positions use 3 to the power of half the position, with no shift.
    if n % 2 == 1:
        return 2 ** ((n - 1) // 2)
    return 3 ** (n // 2)
