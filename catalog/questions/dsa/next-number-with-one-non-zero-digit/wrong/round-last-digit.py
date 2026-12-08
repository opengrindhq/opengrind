def next_one_digit_number(n: int) -> int:
    # Wrong on purpose: rounds only the last digit up.
    return (n // 10 + 1) * 10
