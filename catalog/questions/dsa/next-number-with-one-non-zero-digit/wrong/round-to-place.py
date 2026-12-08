def next_one_digit_number(n: int) -> int:
    # Wrong on purpose: rounds the leading digit up, but forgets that the answer must be strictly greater.
    p = 10 ** (len(str(n)) - 1)
    return -(-n // p) * p
