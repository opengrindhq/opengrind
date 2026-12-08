def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    # Wrong on purpose: the number of digits is used as the number of two-digit codes.
    k = len(digits)
    return min(districts, k) * letters * letters * k ** 4
