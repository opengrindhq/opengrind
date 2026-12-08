def count_repeating_digits(n: int) -> int:
    # Wrong on purpose: counts repeated digit values, not repeated positions.
    digits = str(n)
    return sum(1 for d in set(digits) if digits.count(d) > 1)
