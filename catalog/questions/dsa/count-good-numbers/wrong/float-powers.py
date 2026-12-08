def count_good_numbers(n: int) -> int:
    # Wrong on purpose: the powers are computed as floating-point numbers, which keep only about 16 digits.
    return int(5.0 ** ((n + 1) // 2) * 4.0 ** (n // 2)) % (10**9 + 7)
