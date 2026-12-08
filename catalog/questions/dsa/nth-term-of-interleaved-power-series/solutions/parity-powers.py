def nth_term(n: int) -> int:
    if n % 2 == 1:
        return 2 ** ((n - 1) // 2)
    return 3 ** (n // 2 - 1)
