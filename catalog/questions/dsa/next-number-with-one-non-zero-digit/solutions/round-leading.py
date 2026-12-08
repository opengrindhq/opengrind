def next_one_digit_number(n: int) -> int:
    p = 10 ** (len(str(n)) - 1)
    lead = n // p
    return (lead + 1) * p
